Imports System.Data
Imports System.Linq
Imports NTSInformatica.CLN__STD
Imports System.Globalization

<Serializable()>
Public Class CLEHHIDBC
    Inherits CLE__BASE

#Region "variabili"


    Public oCldIdbc As CLDHHIDBC  'oggetto DAL

    ' Elenco oggetti che rappresentano le distinte base
    Public olsDistinteBase As New List(Of HHDTO_distbas)

    ' Elenco anomalie riscontrate durante l'integrazione delle MP
    Public olsErroriImportazione As New List(Of String)

    ' dizionario dei tipi componente (PF, SL, MP)
    Private dizTipiComponenti As New Dictionary(Of String, HH_TipoComponente)(StringComparer.OrdinalIgnoreCase)


    ' Elenco delle distinte normalizzate per ERP
    Public olsDistinteERP As New List(Of HHDTO_distinteERP)

    ' Data inizio validità richiesta all'avvio dell'importazione
    Public Property DataInizioValiditaImportazione As Date?


    Private _oCleGent As CLE__GENT
    Public Property oCleGent() As CLE__GENT
        Get
            If _oCleGent Is Nothing Then
                _oCleGent = NTSIstanziaEInitDll(Of CLE__GENT)()
            End If
            Return _oCleGent
        End Get
        Set(ByVal value As CLE__GENT)
            _oCleGent = value
        End Set
    End Property


#End Region

#Region "moduli"

    Private Moduli_P As Integer = CLN__STD.bsModAll
    Private ModuliExt_P As Integer = CLN__STD.bsModExtAll
    Private ModuliSup_P As Integer = 0
    Private ModuliSupExt_P As Integer = 0
    Private ModuliPtn_P As Integer = 0
    Private ModuliPtnExt_P As Integer = 0

    Public ReadOnly Property Moduli() As Integer
        Get
            Return Moduli_P
        End Get
    End Property
    Public ReadOnly Property ModuliExt() As Integer
        Get
            Return ModuliExt_P
        End Get
    End Property
    Public ReadOnly Property ModuliSup() As Integer
        Get
            Return ModuliSup_P
        End Get
    End Property
    Public ReadOnly Property ModuliSupExt() As Integer
        Get
            Return ModuliSupExt_P
        End Get
    End Property
    Public ReadOnly Property ModuliPtn() As Integer
        Get
            Return ModuliPtn_P
        End Get
    End Property
    Public ReadOnly Property ModuliPtnExt() As Integer
        Get
            Return ModuliPtnExt_P
        End Get
    End Property
#End Region

    Public Overrides Function Init(ByRef App As CLE__APP,
                              ByRef oScriptEngine As INT__SCRIPT, ByRef oCleLbmenu As Object, ByVal strTabella As String,
                              ByVal bFiller1 As Boolean, ByVal strFiller1 As String,
                              ByVal strFiller2 As String) As Boolean
        '-----------------------------------------------------------------------------------------------------------
        '-----------------------------------------------------------------------------------------------------------
        If MyBase.strNomeDal = "BD__BASE" Then MyBase.strNomeDal = "BDHHIDBC"
        MyBase.Init(App, oScriptEngine, oCleLbmenu, strTabella, False, "", "")
        oCldIdbc = CType(MyBase.ocldBase, CLDHHIDBC)
        oCldIdbc.Init(oApp)

        LeggiRegistro()
        Return True
    End Function

    Public Overridable Sub LeggiRegistro()
        Try


        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, "")
        End Try
    End Sub


    Public Overridable Function GetData_from_DBCent() As Boolean

        Dim dttLink As DataTable = Nothing ' BOMDB_LINK
        ' Dim dttFigli As DataTable = Nothing
        Dim dttArticoli As DataTable = Nothing ' BOMDB_DOC
        Dim ds As New DataSet
        Dim dttConfigurazioniMP As DataTable = Nothing
        Dim dttCodiciArticoliERP As DataTable = Nothing

        Try
            olsDistinteBase.Clear()
            olsErroriImportazione.Clear()
            dizTipiComponenti.Clear()

            ' leggo l'intera tabella BOMDB_LINK e BOMDB_DOC
            If Not oCldIdbc.GetDataDBCent(ds) Then Return False

            dttLink = ds.Tables("BOMDB_LINK")
            dttArticoli = ds.Tables("BOMDB_DOC")

            If dttLink Is Nothing OrElse dttArticoli Is Nothing Then
                ThrowRemoteEvent(New NTSEventArgs("", "Tabelle BOMDB_LINK o BOMDB_DOC non disponibili."))
            End If

            ' --------------------------------------------------
            ' Leggo le configurazioni delle materie prime
            ' --------------------------------------------------
            dttConfigurazioniMP =
            oCldIdbc.LeggiConfigurazioniMP(strDittaCorrente)

            If dttConfigurazioniMP Is Nothing Then
                Throw New Exception(
                "Impossibile leggere le configurazioni delle materie prime."
            )
            End If


            If dttConfigurazioniMP.Rows.Count = 0 Then
                olsErroriImportazione.Add(
                    "ATTENZIONE: nessuna configurazione materia prima " &
                    "presente per la ditta " & strDittaCorrente
                )
            End If

            ' --------------------------------------------------
            ' Leggo una sola volta i codici dell'anagrafica ARTICO
            ' della ditta corrente.
            ' In caso di errore interrompo l'elaborazione.
            ' --------------------------------------------------

            dttCodiciArticoliERP = oCldIdbc.LeggiCodiciArticoli(strDittaCorrente)

            If dttCodiciArticoliERP Is Nothing Then
                ThrowRemoteEvent(New NTSEventArgs("", "Impossibile leggere l'anagrafica articoli (ARTICO)"))
            End If

            ' Creo un insieme contenente tutti i codici ERP.
            ' HashSet consente ricerche molto rapide.

            Dim hsCodiciArticoliERP As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each drArticoloERP As DataRow In dttCodiciArticoliERP.Rows
                Dim strCodiceERP As String = Convert.ToString(drArticoloERP("ar_codart")).Trim()
                If Not String.IsNullOrWhiteSpace(strCodiceERP) Then
                    hsCodiciArticoliERP.Add(strCodiceERP)
                End If
            Next


            ' --------------------------------------------------
            ' Creo gli indici
            ' --------------------------------------------------
            ' Ricostruisce la classificazione dei componenti
            ' sulla base delle relazioni esportate da DBCent.
            CreaIndiceTipiComponenti(dttLink)


            ' Creo l'indice delle anagrafiche articoli
            Dim dizArticoli As Dictionary(Of String, HHDTO_articolo) = CreaIndiceArticoli(dttArticoli)

            ' -------------------------
            ' --------------------------------------------------
            ' Individuo gli UID degli articoli effettivamente
            ' utilizzati nelle distinte.
            '
            ' BOM_PARENT identifica gli articoli padre,
            ' BOM_CHILD identifica i componenti.
            ' --------------------------------------------------

            Dim hsUidArticoliInDistinte As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            For Each drLink As DataRow In dttLink.Rows
                Dim strUidPadre As String = Convert.ToString(drLink("BOM_PARENT")).Trim()
                Dim strUidFiglio As String = Convert.ToString(drLink("BOM_CHILD")).Trim()
                If Not String.IsNullOrWhiteSpace(strUidPadre) Then
                    hsUidArticoliInDistinte.Add(strUidPadre)
                End If
                If Not String.IsNullOrWhiteSpace(strUidFiglio) Then
                    hsUidArticoliInDistinte.Add(strUidFiglio)
                End If
            Next

            ' --------------------------------------------------
            ' Verifico l'esistenza in Business di tutti e soli
            ' gli articoli DBCent effettivamente presenti nelle distinte.
            '
            ' Le MP gestionali create successivamente non vengono
            ' sottoposte a questo controllo.
            ' --------------------------------------------------

            For Each oArticoloDBCent As HHDTO_articolo In dizArticoli.Values

                If hsUidArticoliInDistinte.Contains(oArticoloDBCent.BOM_UID) Then
                    Dim strCodiceDBCent As String = Convert.ToString(oArticoloDBCent.CODE).Trim()
                    oArticoloDBCent.EsistenteInGestionale = Not String.IsNullOrWhiteSpace(strCodiceDBCent) AndAlso
                                                            hsCodiciArticoliERP.Contains(strCodiceDBCent)
                End If

            Next


            ' --------------------------

            ' --------------------------------------------------
            ' Individuo le distinte radice
            ' --------------------------------------------------
            ' Una radice è identificata da BOM_ORDER = BOM_PARENT.
            Dim hsDistinte As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim lstCodiciDistinte As New List(Of String)

            For Each dr As DataRow In dttLink.Rows

                Dim strOrder As String = Convert.ToString(dr("BOM_ORDER")).Trim()
                Dim strParent As String = Convert.ToString(dr("BOM_PARENT")).Trim()

                If String.IsNullOrWhiteSpace(strOrder) Then Continue For

                If String.Equals(strOrder, strParent, StringComparison.OrdinalIgnoreCase) Then
                    If hsDistinte.Add(strOrder) Then
                        lstCodiciDistinte.Add(strOrder)
                    End If
                End If

            Next


            ' --------------------------------------------------
            ' Ricostruisco ogni distinta
            ' --------------------------------------------------
            ' Creo una distinta per ogni BOM_ORDER individuato.
            For Each strCodiceDistinta As String In lstCodiciDistinte

                Dim oArticoloRadice As HHDTO_articolo = Nothing

                If Not dizArticoli.TryGetValue(strCodiceDistinta, oArticoloRadice) Then
                    ThrowRemoteEvent(New NTSEventArgs("", "Anagrafica non trovata per la distinta: " & strCodiceDistinta))
                End If

                ' Estraggo esclusivamente le righe appartenenti alla distinta corrente.
                Dim righeDistinta() As DataRow = dttLink.Select("BOM_ORDER = " & CStrSQL(strCodiceDistinta))
                Dim dttBom As DataTable = dttLink.Clone()

                For Each dr As DataRow In righeDistinta
                    dttBom.ImportRow(dr)
                Next

                ' Creo l'oggetto distinta.
                Dim oDistinta As New HHDTO_distbas With {
                    .strCoddb = strCodiceDistinta,
                    .oCodiceDistinta = oArticoloRadice
                }

                ' Avvio la ricostruzione dalla radice.
                LeggiRicorsivanenteDistinte(
                    dttBom,
                    strCodiceDistinta,
                    oDistinta.oMovdis,
                    dizArticoli,
                    1
                )

                ' Integrazione delle materie prime gestionali
                IntegraMateriePrime(
                oDistinta,
                dttConfigurazioniMP
            )

                olsDistinteBase.Add(oDistinta)

            Next


            Return True

        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, "")
        End Try
    End Function



    ''' <summary>
    ''' Legge la distinta base fino all'ultimo livello.
    ''' </summary>
    Public Overridable Sub LeggiRicorsivanenteDistinte(
        ByVal dttBom As DataTable,
        ByVal strCodicePadre As String,
        ByRef lstRelazioni As List(Of HHDTO_movdis_row),
        ByVal dizArticoli As Dictionary(Of String, HHDTO_articolo),
        ByVal intLivello As Integer)

        Try
            Dim hsPercorso As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            hsPercorso.Add(strCodicePadre)
            LeggiDistintaRicorsiva(
                dttBom,
                strCodicePadre,
                lstRelazioni,
                dizArticoli,
                hsPercorso
            )
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, oApp.InfoError)
        End Try

    End Sub


    ''' <summary>
    ''' Ricostruisce le relazioni padre-figlio verificando i cicli
    ''' lungo il percorso ricorsivo corrente.
    ''' </summary>
    Public Overridable Sub LeggiDistintaRicorsiva(
                                ByVal dttBom As DataTable,
                                ByVal strCodicePadre As String,
                                ByRef lstRelazioni As List(Of HHDTO_movdis_row),
                                ByVal dizArticoli As Dictionary(Of String, HHDTO_articolo),
                                ByVal hsPercorso As HashSet(Of String)
                           )

        Try



            ' Cerco tutti i figli del padre corrente.
            Dim righe() As DataRow =
        dttBom.Select("BOM_PARENT = " & CStrSQL(strCodicePadre))

            For Each dr As DataRow In righe

                Dim strCodiceFiglio As String =
                Convert.ToString(dr("BOM_CHILD")).Trim()

                If String.IsNullOrWhiteSpace(strCodiceFiglio) Then
                    Continue For
                End If

                ' Verifico che le anagrafiche siano disponibili.
                Dim oArticoloPadre As HHDTO_articolo = Nothing
                Dim oArticoloFiglio As HHDTO_articolo = Nothing

                If Not dizArticoli.TryGetValue(strCodicePadre, oArticoloPadre) Then
                    ThrowRemoteEvent(New NTSEventArgs("", "Anagrafica padre non trovata: " & strCodicePadre))
                End If

                If Not dizArticoli.TryGetValue(strCodiceFiglio, oArticoloFiglio) Then
                    ThrowRemoteEvent(New NTSEventArgs("", "Anagrafica figlio non trovata: " & strCodiceFiglio))
                End If

                ' Verifico che il figlio non sia già presente
                ' nel percorso corrente.
                If hsPercorso.Contains(strCodiceFiglio) Then
                    ThrowRemoteEvent(New NTSEventArgs("", "Rilevato un ciclo nella distinta. UID coinvolto: " & strCodiceFiglio))
                End If

                ' Verifico se il figlio possiede ulteriori componenti
                ' nella distinta corrente.
                Dim righeFigli() As DataRow =
                dttBom.Select("BOM_PARENT = " & CStrSQL(strCodiceFiglio))

                Dim blnUltimoLivello As Boolean = (righeFigli.Length = 0)

                ' Creo la relazione padre-figlio.
                Dim objRelazione As New HHDTO_movdis_row With {
                .UID_Padre = strCodicePadre,
                .UID_Figlio = strCodiceFiglio,
                .oCodicePadre = oArticoloPadre,
                .oCodiceFiglio = oArticoloFiglio,
                .Quantita = Convert.ToDecimal(dr("BOM_QTY")),
                .Posizione = Convert.ToString(dr("BOM_POS")),
                .UltimoLivello = blnUltimoLivello
            }

                lstRelazioni.Add(objRelazione)

                ' Se non è una foglia, scendo al livello successivo.
                If Not blnUltimoLivello Then

                    hsPercorso.Add(strCodiceFiglio)

                    LeggiDistintaRicorsiva(
                    dttBom,
                    strCodiceFiglio,
                    lstRelazioni,
                    dizArticoli,
                    hsPercorso
                )

                    hsPercorso.Remove(strCodiceFiglio)

                End If
            Next

        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, oApp.InfoError)
        End Try

    End Sub



    ''' <summary>
    ''' Crea l'indice per l'anagrafica articoli di DBCent
    ''' </summary>
    ''' <param name="dttArticoli"></param>
    ''' <returns></returns>
    Public Overridable Function CreaIndiceArticoli(ByVal dttArticoli As DataTable) As Dictionary(Of String, HHDTO_articolo)

        ' collezione di HHDTO_articolo 
        Dim dizArticoli As New Dictionary(Of String, HHDTO_articolo)(StringComparer.OrdinalIgnoreCase)

        For Each dr As DataRow In dttArticoli.Rows

            Dim strUID As String = Convert.ToString(dr!BOM_UID).Trim()

            If String.IsNullOrWhiteSpace(strUID) Then Continue For

            If dizArticoli.ContainsKey(strUID) Then
                ThrowRemoteEvent(New NTSEventArgs("", $"Codice BOM_UID duplicato in BOMDB_DOC: {strUID}"))
            End If

            Dim oArticolo As New HHDTO_articolo With {
                    .BOM_UID = strUID,
                    .CODE = Convert.ToString(dr!CODE),
                    .DESC1 = Convert.ToString(dr!DESC1),
                    .UM = "PZ",
                    .MATERIAL = Convert.ToString(dr("MATERIAL")).Trim(),
                    .DESC3 = Convert.ToString(dr("DESC3")).Trim(),
                    .DESC4 = Convert.ToString(dr("DESC4")).Trim(),
                    .DESC5 = Convert.ToString(dr("DESC5")).Trim(),
                    .CODE_CLASS_1 = Convert.ToString(dr("CODE_CLASS_1")).Trim(),
                    .WEIGHT = LeggiPeso(dr("WEIGHT"))
                }

            dizArticoli.Add(strUID, oArticolo)

        Next

        Return dizArticoli

    End Function


    ''' <summary>
    ''' Main function. E' quella che viene richiamata dal livello superiore e che guida
    ''' tutto l'import
    ''' </summary>
    ''' <returns></returns>
    Public Overridable Function ElaboraDati() As Boolean

        Try

            If Not GetData_from_DBCent() Then
                Return False
            End If

            Return True
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, oApp.InfoError)
        End Try
    End Function


    ''' <summary>
    ''' Restituisce il tipo componente (PF,SL,MP) dell'articolo corrispondente all'UID indicato
    ''' </summary>
    ''' <param name="strUID"></param>
    ''' <param name="tipo"></param>
    ''' <returns></returns>
    Public Overridable Function TryGetTipoComponente(
                                            ByVal strUID As String,
                                            ByRef tipo As HH_TipoComponente
                                        ) As Boolean

        If String.IsNullOrWhiteSpace(strUID) Then Return False
        If dizTipiComponenti Is Nothing Then Return False
        Return dizTipiComponenti.TryGetValue(strUID.Trim(), tipo)

    End Function



    ''' <summary>
    ''' Converte un valore in Decimal gestendo
    ''' correttamente i separatori decimali italiani
    ''' e internazionali.
    ''' </summary>
    Public Overridable Function TryLeggiDecimale(
                            ByVal valore As Object,
                            ByRef risultato As Decimal
                        ) As Boolean

        risultato = 0D

        If valore Is Nothing OrElse IsDBNull(valore) Then
            Return False
        End If

        Try

            ' Se il valore è già numerico non serve
            ' effettuare alcuna normalizzazione.
            If Not TypeOf valore Is String Then

                risultato = Convert.ToDecimal(
                valore,
                CultureInfo.InvariantCulture
            )

                Return True

            End If

            Dim strValore As String =
            Convert.ToString(valore).Trim()

            If strValore = "" Then Return False

            ' Elimino eventuali spazi interni.
            strValore = strValore.Replace(" ", "")
            strValore = strValore.Replace(
            ChrW(160),
            ""
        )

            Dim intPosVirgola As Integer =
            strValore.LastIndexOf(",")

            Dim intPosPunto As Integer =
            strValore.LastIndexOf(".")

            ' Se sono presenti entrambi i separatori,
            ' considero decimale quello più a destra.
            If intPosVirgola >= 0 AndAlso intPosPunto >= 0 Then

                If intPosVirgola > intPosPunto Then

                    ' Esempio: 1.234,56
                    strValore = strValore.Replace(".", "")
                    strValore = strValore.Replace(",", ".")

                Else

                    ' Esempio: 1,234.56
                    strValore = strValore.Replace(",", "")

                End If

            ElseIf intPosVirgola >= 0 Then

                ' Esempio: 3,00
                strValore = strValore.Replace(",", ".")

            End If

            Return Decimal.TryParse(
            strValore,
            NumberStyles.AllowLeadingSign Or
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            risultato
        )

        Catch ex As Exception

            CLN__STD.GestErr(ex, Me, oApp.InfoError)
            Return False

        End Try

    End Function



    ''' <summary>
    ''' Costruisce la chiave univoca materiale + spessore.
    ''' </summary>
    Public Overridable Function CreaChiaveMateriaPrima(
                                                ByVal materiale As Object,
                                                ByVal spessore As Object
                                            ) As String

        Dim strMateriale As String =
        NormalizzaMateriale(materiale)

        Dim decSpessore As Decimal

        If strMateriale = "" Then Return ""

        If Not TryLeggiDecimale(spessore, decSpessore) Then
            Return ""
        End If

        ' Rimuove gli zeri decimali non significativi.
        decSpessore = Decimal.Parse(
        decSpessore.ToString(
            "G29",
            CultureInfo.InvariantCulture
        ),
        CultureInfo.InvariantCulture
    )

        Return strMateriale & "|" &
           decSpessore.ToString(
               "G29",
               CultureInfo.InvariantCulture
           )

    End Function


    Public Overridable Function NormalizzaMateriale(ByVal valore As Object) As String

        If valore Is Nothing OrElse IsDBNull(valore) Then
            Return ""
        End If

        Dim risultato As String = Convert.ToString(valore)

        ' Uniforma gli spazi, compresi quelli non separabili.
        risultato = risultato.Replace(ChrW(160), " ")

        ' Elimina gli spazi iniziali e finali.
        risultato = risultato.Trim()

        ' Uniforma maiuscole e minuscole.
        risultato = risultato.ToUpperInvariant()

        Return risultato

    End Function





    ''' <summary>
    ''' Creazione indice componenti
    ''' </summary>
    ''' <param name="dttLink"></param>
    Public Overridable Sub CreaIndiceTipiComponenti(ByVal dttLink As DataTable)

        Dim hsPadri As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim hsFigli As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim dizNuovo As New Dictionary(Of String, HH_TipoComponente)(StringComparer.OrdinalIgnoreCase)

        ' Individua tutti gli articoli presenti come padre e come figlio.
        For Each dr As DataRow In dttLink.Rows

            Dim strUidPadre As String = Convert.ToString(dr("BOM_PARENT")).Trim()
            Dim strUidFiglio As String = Convert.ToString(dr("BOM_CHILD")).Trim()
            If strUidPadre <> "" Then hsPadri.Add(strUidPadre)
            If strUidFiglio <> "" Then hsFigli.Add(strUidFiglio)

        Next

        ' Classificazione degli articoli presenti come padre.
        For Each strUID As String In hsPadri

            If hsFigli.Contains(strUID) Then
                dizNuovo.Add(strUID, HH_TipoComponente.SL)
            Else
                dizNuovo.Add(strUID, HH_TipoComponente.PF)
            End If

        Next

        ' Gli articoli presenti esclusivamente come figli sono materie prime.
        For Each strUID As String In hsFigli

            If Not hsPadri.Contains(strUID) Then
                dizNuovo.Add(strUID, HH_TipoComponente.MP)
            End If

        Next

        dizTipiComponenti = dizNuovo

    End Sub


    ''' <summary>
    ''' Integra le materie prime gestionali
    ''' sotto le foglie classificate LAMIERA.
    ''' </summary>
    Public Overridable Sub IntegraMateriePrime(
        ByVal oDistinta As HHDTO_distbas,
        ByVal dttConfigurazioniMP As DataTable
    )

        Try

            ' --------------------------------------------------
            ' Creo l'indice delle configurazioni
            ' --------------------------------------------------
            Dim dizConfigurazioni As New Dictionary(
                Of String, List(Of DataRow)
            )(StringComparer.OrdinalIgnoreCase)

            For Each dr As DataRow In dttConfigurazioniMP.Rows

                Dim strMateriale As String =
                    Convert.ToString(dr("tb_materiale")).Trim()

                Dim decSpessore As Decimal

                If strMateriale = "" Then Continue For

                If Not TryLeggiDecimale(
                    dr("tb_spessore"),
                    decSpessore
                ) Then
                    Continue For
                End If

                Dim strChiave As String =
                    CreaChiaveMateriaPrima(
                        strMateriale,
                        decSpessore
                    )

                If Not dizConfigurazioni.ContainsKey(strChiave) Then

                    dizConfigurazioni.Add(
                        strChiave,
                        New List(Of DataRow)
                    )

                End If

                dizConfigurazioni(strChiave).Add(dr)

            Next

            ' --------------------------------------------------
            ' Esamino le relazioni della distinta
            ' --------------------------------------------------
            For Each oRelazione As HHDTO_movdis_row In oDistinta.oMovdis

                ' Considero esclusivamente le foglie DBCent
                If Not oRelazione.UltimoLivello Then Continue For

                Dim oArticolo As HHDTO_articolo =
                    oRelazione.oCodiceFiglio

                If oArticolo Is Nothing Then Continue For

                ' --------------------------------------------------
                ' Verifico la classificazione LAMIERA
                ' --------------------------------------------------
                If Not String.Equals(
                    Convert.ToString(oArticolo.CODE_CLASS_1).Trim(),
                    "LAMIERA",
                    StringComparison.OrdinalIgnoreCase
                ) Then

                    Continue For

                End If

                ' Per impostazione predefinita considero fallita
                ' l'associazione. Diventerà True solo al termine
                ' positivo di tutti i controlli e della creazione MP.
                oRelazione.AssociazioneMateriaPrimaRiuscita = False

                ' La foglia LAMIERA viene classificata come SL
                If dizTipiComponenti.ContainsKey(oArticolo.BOM_UID) Then

                    dizTipiComponenti(oArticolo.BOM_UID) =
                        HH_TipoComponente.SL

                End If

                ' --------------------------------------------------
                ' Verifico il materiale
                ' --------------------------------------------------
                Dim strMateriale As String =
                    Convert.ToString(oArticolo.MATERIAL).Trim()

                If strMateriale = "" Then

                    olsErroriImportazione.Add(
                        "Materiale DBCent non valorizzato per articolo: " &
                        oArticolo.CODE
                    )

                    Continue For

                End If

                ' --------------------------------------------------
                ' Normalizzo lo spessore
                ' --------------------------------------------------
                Dim decSpessore As Decimal

                If Not TryLeggiDecimale(
                    oArticolo.DESC3,
                    decSpessore
                ) Then

                    olsErroriImportazione.Add(
                        "Spessore non valido per articolo DBCent: " &
                        oArticolo.CODE &
                        " - MATERIAL: " & strMateriale &
                        " - DESC3: " & oArticolo.DESC3
                    )

                    Continue For

                End If

                ' --------------------------------------------------
                ' Cerco la configurazione
                ' --------------------------------------------------
                Dim strChiave As String =
                    CreaChiaveMateriaPrima(
                        strMateriale,
                        decSpessore
                    )

                Dim lstConfigurazioni As List(Of DataRow) = Nothing

                If Not dizConfigurazioni.TryGetValue(
                    strChiave,
                    lstConfigurazioni
                ) Then

                    olsErroriImportazione.Add(
                        "Materia prima non configurata per articolo: " &
                        oArticolo.CODE &
                        " - MATERIAL: " & strMateriale &
                        " - SPESSORE: " & decSpessore.ToString(
                            "G",
                            CultureInfo.InvariantCulture
                        )
                    )

                    Continue For

                End If

                ' --------------------------------------------------
                ' Verifico eventuali configurazioni duplicate
                ' --------------------------------------------------
                If lstConfigurazioni.Count <> 1 Then

                    olsErroriImportazione.Add(
                        "Configurazione materia prima ambigua per articolo: " &
                        oArticolo.CODE &
                        " - MATERIAL: " & strMateriale &
                        " - SPESSORE: " & decSpessore.ToString(
                            "G",
                            CultureInfo.InvariantCulture
                        )
                    )

                    Continue For

                End If

                Dim drConfigurazione As DataRow =
                    lstConfigurazioni(0)

                ' --------------------------------------------------
                ' Recupero il codice e la descrizione MP
                ' --------------------------------------------------
                Dim strCodiceMP As String =
                    Convert.ToString(
                        drConfigurazione("tb_codart")
                    ).Trim()

                Dim strDescrizioneMP As String =
                    Convert.ToString(
                        drConfigurazione("xx_desart")
                    ).Trim()

                If strCodiceMP = "" Then

                    olsErroriImportazione.Add(
                        "Codice materia prima mancante nella configurazione: " &
                        oArticolo.CODE
                    )

                    Continue For

                End If

                If strDescrizioneMP = "" Then
                    strDescrizioneMP = strCodiceMP
                End If

                ' --------------------------------------------------
                ' Creo l'anagrafica della materia prima gestionale
                ' --------------------------------------------------
                Dim oMateriaPrima As New HHDTO_articolo With {
                    .BOM_UID = "MPGEST_" & oArticolo.BOM_UID,
                    .CODE = strCodiceMP,
                    .DESC1 = strDescrizioneMP,
                    .UM = "KG",
                    .IsMateriaPrimaGestionale = True
                }

                ' --------------------------------------------------
                ' Associo la materia prima alla relazione originale
                ' --------------------------------------------------
                oRelazione.oMateriaPrimaGestionale = oMateriaPrima

                ' Quantità esattamente uguale a BOMDB_DOC.WEIGHT
                oRelazione.QuantitaMateriaPrima = oArticolo.WEIGHT

                ' Associazione completata correttamente.
                oRelazione.AssociazioneMateriaPrimaRiuscita = True

            Next

        Catch ex As Exception

            CLN__STD.GestErr(ex, Me, oApp.InfoError)

        End Try

    End Sub



    Public Overridable Function LeggiPeso(ByVal valore As Object) As Decimal

        If valore Is Nothing OrElse IsDBNull(valore) Then
            Return 0D
        End If

        ' Se il dato è già numerico, non effettuare
        ' conversioni tramite stringa.
        If Not TypeOf valore Is String Then

            Return Convert.ToDecimal(
            valore,
            CultureInfo.InvariantCulture
        )

        End If

        Dim strValore As String =
        Convert.ToString(valore).Trim()

        If strValore = "" Then Return 0D

        strValore = strValore.Replace(ChrW(160), "")
        strValore = strValore.Replace(" ", "")

        ' WEIGHT proveniente da DBCent:
        ' il punto è il separatore decimale.
        strValore = strValore.Replace(",", ".")

        Dim decRisultato As Decimal

        If Not Decimal.TryParse(
        strValore,
        NumberStyles.AllowLeadingSign Or
        NumberStyles.AllowDecimalPoint,
        CultureInfo.InvariantCulture,
        decRisultato
    ) Then

            Throw New FormatException(
            "Valore WEIGHT non valido: " & strValore
        )

        End If

        Return decRisultato

    End Function


    ''' <returns></returns>
    ''' <summary>
    ''' Normalizza le distinte DBCent nella struttura richiesta da ERP.
    ''' Ogni oggetto rappresenta un codice padre e tutti i suoi figli diretti.
    ''' </summary>
    ''' <returns></returns>
    Public Overridable Function ImportaDistinte() As Boolean

        Try

            ' --------------------------------------------------
            ' Verifico la disponibilità delle distinte originali
            ' --------------------------------------------------
            If olsDistinteBase Is Nothing OrElse olsDistinteBase.Count = 0 Then
                Return False
            End If

            ' --------------------------------------------------
            ' Verifico la data iniziale di validità
            ' --------------------------------------------------
            If Not DataInizioValiditaImportazione.HasValue Then
                olsErroriImportazione.Add("Data inizio validità non impostata.")
                Return False
            End If

            Dim dtInizioValidita As Date = DataInizioValiditaImportazione.Value

            Dim dtFineValidita As New Date(2099, 12, 31)

            ' --------------------------------------------------
            ' Inizializzo le collezioni
            ' --------------------------------------------------
            olsDistinteERP.Clear()

            ' Dizionario utilizzato per raggruppare le distinte
            ' in base al codice articolo padre.
            Dim dizDistinteERP As New Dictionary(Of String, HHDTO_distinteERP)(StringComparer.OrdinalIgnoreCase)

            ' --------------------------------------------------
            ' Scorro tutte le distinte originali DBCent
            ' --------------------------------------------------
            For Each oDistinta As HHDTO_distbas In olsDistinteBase

                If oDistinta Is Nothing OrElse oDistinta.oMovdis Is Nothing Then
                    Continue For
                End If

                ' --------------------------------------------------
                ' Scorro tutte le relazioni padre-figlio
                ' --------------------------------------------------
                For Each oMovdis As HHDTO_movdis_row In oDistinta.oMovdis

                    ' --------------------------------------------------
                    ' 1. Inserisco la relazione originale DBCent
                    ' --------------------------------------------------
                    If Not AggiungiRelazioneDistintaERP(
                                                            oMovdis,
                                                            dizDistinteERP,
                                                            dtInizioValidita,
                                                            dtFineValidita
                                                        ) Then

                        Return False

                    End If

                    ' --------------------------------------------------
                    ' 2. Verifico l'eventuale MP gestionale
                    ' --------------------------------------------------
                    If oMovdis.oMateriaPrimaGestionale IsNot Nothing AndAlso oMovdis.AssociazioneMateriaPrimaRiuscita Then

                        ' --------------------------------------------------
                        ' Creo una nuova relazione:
                        ' LAMIERA -> MP GESTIONALE
                        ' --------------------------------------------------
                        Dim oRelazioneMP As New HHDTO_movdis_row
                        With oRelazioneMP
                            .UID_Padre = oMovdis.oCodiceFiglio.BOM_UID
                            .UID_Figlio = oMovdis.oMateriaPrimaGestionale.BOM_UID
                            .oCodicePadre = oMovdis.oCodiceFiglio
                            .oCodiceFiglio = oMovdis.oMateriaPrimaGestionale
                            .Quantita = oMovdis.QuantitaMateriaPrima
                            .Posizione = String.Empty
                            .UltimoLivello = True
                        End With

                        ' --------------------------------------------------
                        ' Inserisco la relazione nella distinta ERP
                        ' del codice padre LAMIERA
                        ' --------------------------------------------------
                        If Not AggiungiRelazioneDistintaERP(oRelazioneMP,
                                                        dizDistinteERP,
                                                        dtInizioValidita,
                                                        dtFineValidita
                                                        ) Then

                            Return False
                        End If
                    End If
                Next
            Next

            ' --------------------------------------------------
            ' 3. Verifico che siano state create delle distinte
            ' --------------------------------------------------
            If olsDistinteERP.Count = 0 Then
                Return False
            End If

            ' --------------------------------------------------
            ' 4. Scorro tutte le distinte normalizzate
            ' --------------------------------------------------
            For Each oDistintaERP As HHDTO_distinteERP In olsDistinteERP


                If Not CreaArticoliDistintaBase(oDistintaERP) Then

                End If

                If Not oCldIdbc.InserisciDistinta(strDittaCorrente, oDistintaERP) Then

                End If
                '
                ' Codice padre:
                ' oDistintaERP.oArticoloPadre.CODE
                '
                ' 2. In base all'esistenza:
                '
                ' - Distinta esistente
                ' - Distinta non esistente
                '
                ' 3. Tua logica di gestione/scrittura
                '
                ' Componenti diretti:
                ' oDistintaERP.olsComponenti

                ' ==================================================

            Next

            Return True

        Catch ex As Exception

            CLN__STD.GestErr(ex, Me, oApp.InfoError)

            Return False

        End Try

    End Function


    Public lsLista As New List(Of String)
    Public Overridable Function CreaArticoliDistintaBase(oDistintaERP As HHDTO_distinteERP) As Boolean

        Dim dsTmp As DataSet
        Dim bInSilence As Boolean = True
        Dim oCleGarti As CLE__GARTI = Nothing
        Dim strArti As String = ""
        Try

            ' controllo prima il codice padrea
            If Not oDistintaERP.oArticoloPadre.EsistenteInGestionale Then
                oCleGarti = CType(oCleGent.Istanzia("BE__GARTI", bInSilence), CLE__GARTI)
                strArti = oDistintaERP.oArticoloPadre.CODE
                lsLista.Add(strArti)
                dsTmp = New DataSet
                dsTmp = oCleGarti.Nuovo(strArti)
                With dsTmp.Tables("ARTICO").Rows(0)
                    !ar_descr = oDistintaERP.oArticoloPadre.DESC1
                    !ar_unmis = oDistintaERP.oArticoloPadre.UM
                    !ar_note = "ARTICOLO CREATO TRAMITE GENT"
                End With
                If oCleGarti.Salva() Then
                    oApp.MsgBoxErr("Articolo """ & strArti & """ NON creato!")
                End If
            End If


            ' poi controlli i figli
            For Each oComponente As HHDTO_movdis_row In oDistintaERP.olsComponenti
                If Not oComponente.oCodiceFiglio.EsistenteInGestionale Then
                    oCleGarti = CType(oCleGent.Istanzia("BE__GARTI", bInSilence), CLE__GARTI)
                    strArti = oComponente.oCodiceFiglio.CODE
                    lsLista.Add(strArti)
                    dsTmp = New DataSet
                    dsTmp = oCleGarti.Nuovo(strArti)
                    With dsTmp.Tables("ARTICO").Rows(0)
                        !ar_descr = oComponente.oCodiceFiglio.DESC1
                        !ar_unmis = oComponente.oCodiceFiglio.UM
                        !ar_note = "ARTICOLO CREATO TRAMITE GENT"
                    End With
                    If Not oCleGarti.Salva() Then
                        oApp.MsgBoxErr("Articolo """ & strArti & """ NON creato!")
                    End If
                End If
            Next


            Return True
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, oApp.InfoError)
        End Try
    End Function

    Public Overridable Function AggiungiRelazioneDistintaERP(
                                                            ByVal oRelazione As HHDTO_movdis_row,
                                                            ByVal dizDistinteERP As Dictionary(Of String, HHDTO_distinteERP),
                                                            ByVal dtInizioValidita As Date,
                                                            ByVal dtFineValidita As Date
                                                        ) As Boolean

        Try

            If oRelazione Is Nothing OrElse
               oRelazione.oCodicePadre Is Nothing OrElse
               oRelazione.oCodiceFiglio Is Nothing Then

                olsErroriImportazione.Add(
                    "Relazione padre-figlio non valida."
                )

                Return False

            End If

            Dim strCodicePadre As String =
                Convert.ToString(oRelazione.oCodicePadre.CODE).Trim()

            Dim strCodiceFiglio As String =
                Convert.ToString(oRelazione.oCodiceFiglio.CODE).Trim()

            If strCodicePadre = "" OrElse strCodiceFiglio = "" Then

                olsErroriImportazione.Add(
                    "Codice padre o codice figlio non valorizzato."
                )

                Return False

            End If

            Dim oDistintaERP As HHDTO_distinteERP = Nothing

            ' --------------------------------------------------
            ' Verifico se esiste già la distinta del padre
            ' --------------------------------------------------
            If Not dizDistinteERP.TryGetValue(
                strCodicePadre,
                oDistintaERP
            ) Then

                ' --------------------------------------------------
                ' Creo una nuova distinta ERP
                ' --------------------------------------------------
                oDistintaERP = New HHDTO_distinteERP With {
                    .oArticoloPadre = oRelazione.oCodicePadre,
                    .DataInizioValidita = dtInizioValidita,
                    .DataFineValidita = dtFineValidita
                }

                dizDistinteERP.Add(
                    strCodicePadre,
                    oDistintaERP
                )

                olsDistinteERP.Add(oDistintaERP)

            End If

            ' --------------------------------------------------
            ' Aggiungo la relazione alla distinta del padre
            ' --------------------------------------------------
            ' Non effettuo aggregazioni:
            ' ogni relazione viene mantenuta singolarmente.

            oDistintaERP.olsComponenti.Add(oRelazione)

            Return True

        Catch ex As Exception

            CLN__STD.GestErr(ex, Me, oApp.InfoError)

            Return False

        End Try

    End Function



End Class
