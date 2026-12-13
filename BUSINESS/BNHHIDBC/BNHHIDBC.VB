Imports System.Data
Imports DevExpress.XtraBars
Imports NTSInformatica.CLN__STD
Imports System.Drawing

Public Class FRMHHIDBC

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

#Region "Variabili"
    Public oCleIdbc As CLEHHIDBC
    Public dsIdbc As DataSet
    Public dcIdbc As BindingSource = New BindingSource()
    Public oCallParams As CLE__CLDP
    Private components As System.ComponentModel.IContainer
    Public WithEvents NtsBarManager1 As NTSInformatica.NTSBarManager
    Public WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Public WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Public WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Public WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Public WithEvents tlbMain As NTSInformatica.NTSBar
    Public WithEvents tlbZoom As NTSInformatica.NTSBarButtonItem
    Public WithEvents tlbStrumenti As NTSInformatica.NTSBarSubItem
    Public WithEvents tlbEspandiTutto As NTSInformatica.NTSBarButtonItem
    Public WithEvents tlbCollassaTutto As NTSInformatica.NTSBarButtonItem
    Public WithEvents tlbGuida As NTSInformatica.NTSBarButtonItem
    Public WithEvents tlbEsci As NTSInformatica.NTSBarButtonItem
    Public WithEvents tlbElabora As NTSBarButtonItem
    Public WithEvents tlbImporta As NTSBarButtonItem
    Public WithEvents pnIdbc As NTSPanel
    Public WithEvents fmRisultati As NTSGroupBox
    Public WithEvents trDiba As NTSTreeView
    Friend WithEvents NtsSplitter1 As NTSSplitter
    Friend WithEvents pnRight As NTSPanel
    Friend WithEvents fmInfo As NTSGroupBox
    Friend WithEvents fmLegenda As NTSGroupBox
    Friend WithEvents lbMpLamieraKO As NTSLabel
    Friend WithEvents lbMpLamieraOK As NTSLabel
    Friend WithEvents lbCodartInesistente As NTSLabel
    Public WithEvents ImageList1 As ImageList

#End Region

    Public Overloads Function Init(ByRef Menu As CLE__MENU, ByRef Param As CLE__CLDP, Optional ByVal Ditta As String = "", Optional ByRef SharedControls As CLE__EVNT = Nothing) As Boolean
        oMenu = Menu
        oApp = oMenu.App
        oCallParams = Param
        If Ditta <> "" Then
            DittaCorrente = Ditta
        Else
            DittaCorrente = oApp.Ditta
        End If

        InitializeComponent()

        '------------------------------------------------
        'Creo e attivo l'entity, in più inizializzo la funzione che dovrà rilevare gli eventi dall'ENTITY stesso
        Dim strErr As String = ""
        Dim objTmp As Object = Nothing
        If CLN__STD.NTSIstanziaDll(oApp.ServerDir, oApp.NetDir, "BNHHIDBC", "BEHHIDBC", objTmp, strErr, False, "", "") = False Then
            oApp.MsgBoxErr(oApp.Tr(Me, 128182574024687500, "ERRORE in fase di creazione Entity:" & vbCrLf & "|" & strErr & "|"))
            Return False
        End If
        oCleIdbc = CType(objTmp, CLEHHIDBC)
        '------------------------------------------------

        AddHandler oCleIdbc.RemoteEvent, AddressOf GestisciEventiEntity
        If oCleIdbc.Init(oApp, NTSScript, oMenu.oCleComm, "", False, "", "") = False Then Return False

        Return True
    End Function

    Public Overridable Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRMHHIDBC))
        Me.NtsBarManager1 = New NTSInformatica.NTSBarManager()
        Me.tlbMain = New NTSInformatica.NTSBar()
        Me.tlbElabora = New NTSInformatica.NTSBarButtonItem()
        Me.tlbImporta = New NTSInformatica.NTSBarButtonItem()
        Me.tlbEspandiTutto = New NTSInformatica.NTSBarButtonItem()
        Me.tlbCollassaTutto = New NTSInformatica.NTSBarButtonItem()
        Me.tlbZoom = New NTSInformatica.NTSBarButtonItem()
        Me.tlbStrumenti = New NTSInformatica.NTSBarSubItem()
        Me.tlbGuida = New NTSInformatica.NTSBarButtonItem()
        Me.tlbEsci = New NTSInformatica.NTSBarButtonItem()
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pnRight = New NTSInformatica.NTSPanel()
        Me.fmLegenda = New NTSInformatica.NTSGroupBox()
        Me.lbCodartInesistente = New NTSInformatica.NTSLabel()
        Me.lbMpLamieraKO = New NTSInformatica.NTSLabel()
        Me.lbMpLamieraOK = New NTSInformatica.NTSLabel()
        Me.fmInfo = New NTSInformatica.NTSGroupBox()
        Me.NtsSplitter1 = New NTSInformatica.NTSSplitter()
        Me.pnIdbc = New NTSInformatica.NTSPanel()
        Me.fmRisultati = New NTSInformatica.NTSGroupBox()
        Me.trDiba = New NTSInformatica.NTSTreeView()
        CType(Me.dttSmartArt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NtsBarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pnRight, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnRight.SuspendLayout()
        CType(Me.fmLegenda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.fmLegenda.SuspendLayout()
        CType(Me.fmInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pnIdbc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnIdbc.SuspendLayout()
        CType(Me.fmRisultati, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.fmRisultati.SuspendLayout()
        Me.SuspendLayout()
        '
        'NtsBarManager1
        '
        Me.NtsBarManager1.Bars.AddRange(New DevExpress.XtraBars.Bar() {Me.tlbMain})
        Me.NtsBarManager1.DockControls.Add(Me.barDockControlTop)
        Me.NtsBarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.NtsBarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.NtsBarManager1.DockControls.Add(Me.barDockControlRight)
        Me.NtsBarManager1.Form = Me
        Me.NtsBarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.tlbZoom, Me.tlbStrumenti, Me.tlbGuida, Me.tlbEsci, Me.tlbElabora, Me.tlbImporta, Me.tlbEspandiTutto, Me.tlbCollassaTutto})
        Me.NtsBarManager1.MaxItemId = 17
        '
        'tlbMain
        '
        Me.tlbMain.BarName = "tlbMain"
        Me.tlbMain.DockCol = 0
        Me.tlbMain.DockRow = 0
        Me.tlbMain.DockStyle = DevExpress.XtraBars.BarDockStyle.Top
        Me.tlbMain.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.tlbElabora), New DevExpress.XtraBars.LinkPersistInfo(Me.tlbImporta), New DevExpress.XtraBars.LinkPersistInfo(Me.tlbEspandiTutto), New DevExpress.XtraBars.LinkPersistInfo(Me.tlbCollassaTutto), New DevExpress.XtraBars.LinkPersistInfo(Me.tlbZoom, True), New DevExpress.XtraBars.LinkPersistInfo(Me.tlbStrumenti, True), New DevExpress.XtraBars.LinkPersistInfo(Me.tlbGuida, True), New DevExpress.XtraBars.LinkPersistInfo(Me.tlbEsci)})
        Me.tlbMain.OptionsBar.AllowQuickCustomization = False
        Me.tlbMain.OptionsBar.DisableClose = True
        Me.tlbMain.OptionsBar.DrawDragBorder = False
        Me.tlbMain.OptionsBar.UseWholeRow = True
        Me.tlbMain.Text = "tlbMain"
        '
        'tlbElabora
        '
        Me.tlbElabora.Caption = "Elabora"
        Me.tlbElabora.Id = 16
        Me.tlbElabora.Name = "tlbElabora"
        Me.tlbElabora.Visible = True
        '
        'tlbImporta
        '
        Me.tlbImporta.Caption = "Importa"
        Me.tlbImporta.Id = 17
        Me.tlbImporta.Name = "tlbImporta"
        Me.tlbImporta.Visible = True
        '
        'tlbEspandiTutto
        '
        Me.tlbEspandiTutto.Caption = "Espandi"
        Me.tlbEspandiTutto.Id = 17
        Me.tlbEspandiTutto.Name = "tlbEspandiTutto"
        Me.tlbEspandiTutto.Visible = True
        '
        'tlbCollassaTutto
        '
        Me.tlbCollassaTutto.Caption = "Collassa"
        Me.tlbCollassaTutto.Id = 18
        Me.tlbCollassaTutto.Name = "tlbCollassaTutto"
        Me.tlbCollassaTutto.Visible = True
        '
        'tlbZoom
        '
        Me.tlbZoom.Caption = "Zoom"
        Me.tlbZoom.Glyph = CType(resources.GetObject("tlbZoom.Glyph"), System.Drawing.Image)
        Me.tlbZoom.Id = 4
        Me.tlbZoom.Name = "tlbZoom"
        Me.tlbZoom.Visible = True
        '
        'tlbStrumenti
        '
        Me.tlbStrumenti.Caption = "Strumenti"
        Me.tlbStrumenti.Glyph = CType(resources.GetObject("tlbStrumenti.Glyph"), System.Drawing.Image)
        Me.tlbStrumenti.Id = 9
        Me.tlbStrumenti.Name = "tlbStrumenti"
        Me.tlbStrumenti.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionInMenu
        Me.tlbStrumenti.Visible = True
        '
        'tlbGuida
        '
        Me.tlbGuida.Caption = "Guida"
        Me.tlbGuida.Glyph = CType(resources.GetObject("tlbGuida.Glyph"), System.Drawing.Image)
        Me.tlbGuida.Id = 13
        Me.tlbGuida.Name = "tlbGuida"
        Me.tlbGuida.Visible = True
        '
        'tlbEsci
        '
        Me.tlbEsci.Caption = "Esci"
        Me.tlbEsci.Glyph = CType(resources.GetObject("tlbEsci.Glyph"), System.Drawing.Image)
        Me.tlbEsci.Id = 14
        Me.tlbEsci.Name = "tlbEsci"
        Me.tlbEsci.Visible = True
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.NtsBarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(698, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 518)
        Me.barDockControlBottom.Manager = Me.NtsBarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(698, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.NtsBarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 518)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(698, 0)
        Me.barDockControlRight.Manager = Me.NtsBarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 518)
        '
        'ImageList1
        '
        Me.ImageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
        Me.ImageList1.ImageSize = New System.Drawing.Size(16, 16)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        '
        'pnRight
        '
        Me.pnRight.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.pnRight.Controls.Add(Me.fmLegenda)
        Me.pnRight.Controls.Add(Me.fmInfo)
        Me.pnRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnRight.Location = New System.Drawing.Point(366, 0)
        Me.pnRight.Name = "pnRight"
        Me.pnRight.Size = New System.Drawing.Size(332, 518)
        Me.pnRight.Visible = True
        '
        'fmLegenda
        '
        Me.fmLegenda.AllowDrop = True
        Me.fmLegenda.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.fmLegenda.Appearance.Options.UseBackColor = True
        Me.fmLegenda.Controls.Add(Me.lbCodartInesistente)
        Me.fmLegenda.Controls.Add(Me.lbMpLamieraKO)
        Me.fmLegenda.Controls.Add(Me.lbMpLamieraOK)
        Me.fmLegenda.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fmLegenda.Location = New System.Drawing.Point(0, 0)
        Me.fmLegenda.Name = "fmLegenda"
        Me.fmLegenda.Size = New System.Drawing.Size(332, 118)
        Me.fmLegenda.Text = "LEGENDA COLORI"
        Me.fmLegenda.Visible = True
        '
        'lbCodartInesistente
        '
        Me.lbCodartInesistente.AutoEllipsis = True
        Me.lbCodartInesistente.BackColor = System.Drawing.Color.Transparent
        Me.lbCodartInesistente.ForeColor = System.Drawing.Color.Red
        Me.lbCodartInesistente.Location = New System.Drawing.Point(4, 72)
        Me.lbCodartInesistente.Name = "lbCodartInesistente"
        Me.lbCodartInesistente.NTSBordeStyle = NTSInformatica.NTSLabel.NTSBorderStyle.FieldDescription
        Me.lbCodartInesistente.Size = New System.Drawing.Size(316, 20)
        Me.lbCodartInesistente.Text = "*** = Articolo non presente in anagrafica"
        Me.lbCodartInesistente.UseMnemonic = False
        '
        'lbMpLamieraKO
        '
        Me.lbMpLamieraKO.AutoEllipsis = True
        Me.lbMpLamieraKO.BackColor = System.Drawing.Color.Transparent
        Me.lbMpLamieraKO.ForeColor = System.Drawing.Color.Red
        Me.lbMpLamieraKO.Location = New System.Drawing.Point(4, 48)
        Me.lbMpLamieraKO.Name = "lbMpLamieraKO"
        Me.lbMpLamieraKO.NTSBordeStyle = NTSInformatica.NTSLabel.NTSBorderStyle.FieldDescription
        Me.lbMpLamieraKO.Size = New System.Drawing.Size(320, 20)
        Me.lbMpLamieraKO.Text = "TESTO = Associazione materia prima LAMIERA non trovata"
        Me.lbMpLamieraKO.UseMnemonic = False
        '
        'lbMpLamieraOK
        '
        Me.lbMpLamieraOK.AutoEllipsis = True
        Me.lbMpLamieraOK.BackColor = System.Drawing.Color.Transparent
        Me.lbMpLamieraOK.ForeColor = System.Drawing.Color.ForestGreen
        Me.lbMpLamieraOK.Location = New System.Drawing.Point(4, 24)
        Me.lbMpLamieraOK.Name = "lbMpLamieraOK"
        Me.lbMpLamieraOK.NTSBordeStyle = NTSInformatica.NTSLabel.NTSBorderStyle.FieldDescription
        Me.lbMpLamieraOK.Size = New System.Drawing.Size(316, 20)
        Me.lbMpLamieraOK.Text = "TESTO = Associazione materia prima LAMIERA trovata"
        Me.lbMpLamieraOK.UseMnemonic = False
        '
        'fmInfo
        '
        Me.fmInfo.AllowDrop = True
        Me.fmInfo.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.fmInfo.Appearance.Options.UseBackColor = True
        Me.fmInfo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.fmInfo.Location = New System.Drawing.Point(0, 118)
        Me.fmInfo.Name = "fmInfo"
        Me.fmInfo.Size = New System.Drawing.Size(332, 400)
        Me.fmInfo.Text = "INFO"
        Me.fmInfo.Visible = True
        '
        'NtsSplitter1
        '
        Me.NtsSplitter1.Dock = System.Windows.Forms.DockStyle.Right
        Me.NtsSplitter1.Location = New System.Drawing.Point(363, 0)
        Me.NtsSplitter1.Name = "NtsSplitter1"
        Me.NtsSplitter1.Size = New System.Drawing.Size(3, 518)
        Me.NtsSplitter1.TabIndex = 8
        Me.NtsSplitter1.TabStop = False
        '
        'pnIdbc
        '
        Me.pnIdbc.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.pnIdbc.Controls.Add(Me.fmRisultati)
        Me.pnIdbc.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnIdbc.Location = New System.Drawing.Point(0, 0)
        Me.pnIdbc.Name = "pnIdbc"
        Me.pnIdbc.Size = New System.Drawing.Size(363, 518)
        Me.pnIdbc.Visible = True
        '
        'fmRisultati
        '
        Me.fmRisultati.AllowDrop = True
        Me.fmRisultati.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.fmRisultati.Appearance.Options.UseBackColor = True
        Me.fmRisultati.Controls.Add(Me.trDiba)
        Me.fmRisultati.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fmRisultati.Location = New System.Drawing.Point(0, 0)
        Me.fmRisultati.Name = "fmRisultati"
        Me.fmRisultati.Size = New System.Drawing.Size(363, 518)
        Me.fmRisultati.Text = "DISTINTE BASE DA IMPORTARE"
        Me.fmRisultati.Visible = True
        '
        'trDiba
        '
        Me.trDiba.Dock = System.Windows.Forms.DockStyle.Fill
        Me.trDiba.Location = New System.Drawing.Point(2, 23)
        Me.trDiba.Name = "trDiba"
        Me.trDiba.Size = New System.Drawing.Size(359, 493)
        Me.trDiba.TabIndex = 0
        '
        'FRMHHIDBC
        '
        Me.ClientSize = New System.Drawing.Size(698, 518)
        Me.Controls.Add(Me.pnIdbc)
        Me.Controls.Add(Me.NtsSplitter1)
        Me.Controls.Add(Me.pnRight)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.HelpButton = True
        Me.Name = "FRMHHIDBC"
        Me.Text = "IMPORT DISTINTE BASE DA DBCENT"
        CType(Me.dttSmartArt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NtsBarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pnRight, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnRight.ResumeLayout(False)
        CType(Me.fmLegenda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.fmLegenda.ResumeLayout(False)
        CType(Me.fmInfo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pnIdbc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnIdbc.ResumeLayout(False)
        CType(Me.fmRisultati, System.ComponentModel.ISupportInitialize).EndInit()
        Me.fmRisultati.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#Region "Form"

    Public Overridable Sub FRMHHIDBC_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            dcIdbc.Dispose()
            If Not dsIdbc Is Nothing Then dsIdbc.Dispose()
        Catch ex As Exception

        End Try
    End Sub



    Public Overridable Sub FRMHHIDBC_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim ds As New DataSet
        Try
            'Predispongo i controlli
            InitControls()

        Catch ex As Exception
            '-------------------------------------------------
            CLN__STD.GestErr(ex, Me, "")
            '-------------------------------------------------
        End Try
    End Sub
#End Region

#Region "Griglia"



#End Region


#Region "Eventi"
    Public Overridable Sub trDiba_AfterExpand(ByVal sender As Object, ByVal e As TreeViewEventArgs)

        Try
            AggiornaImmagineNodo(e.Node)
            trDiba.SelectedNode = e.Node
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, "")
        End Try


    End Sub

    Public Overridable Sub trDiba_AfterCollapse(ByVal sender As Object, ByVal e As TreeViewEventArgs)
        Try
            AggiornaImmagineNodo(e.Node)
            trDiba.SelectedNode = e.Node
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, "")
        End Try
    End Sub

    Public Overridable Sub trDiba_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs)
        AggiornaImmagineNodo(e.Node)
    End Sub

#End Region


    Public Overridable Sub InitControls()
        InitControlsBeginEndInit(Me, False)

        Try
            'Carico le immagini della Toolbar
            Try
                tlbZoom.GlyphPath = (oApp.ChildImageDir & "\zoom.png")
                tlbStrumenti.GlyphPath = (oApp.ChildImageDir & "\options.png")
                tlbGuida.GlyphPath = (oApp.ChildImageDir & "\help.png")
                tlbEsci.GlyphPath = (oApp.ChildImageDir & "\exit.png")
                tlbElabora.GlyphPath = (oApp.ChildImageDir & "\elabora.png")
                tlbEspandiTutto.GlyphPath = (oApp.ChildImageDir & "\BSOR.PNG")
                tlbCollassaTutto.GlyphPath = (oApp.ChildImageDir & "\TESTATA.PNG")
                tlbImporta.GlyphPath = (oApp.ChildImageDir & "\IMPORT.PNG")
            Catch ex As Exception
                'Non gestisco l'errore: 
                'se non c'è una immagine prendo quella a design
            End Try
            tlbMain.NTSSetToolTip()

            oApp.NTSSetImageListSize("TREEVIEW", ImageList1)
            ImageList1.Images.Add("prima", oApp.NTSBitmapFromFile("TREEVIEW", oApp.ChildImageDir & "\materia_prima.png")) ' prima materia prima
            ImageList1.Images.Add("semi", oApp.NTSBitmapFromFile("TREEVIEW", oApp.ChildImageDir & "\tr_closed.png")) 'semi semilavorato
            ImageList1.Images.Add("semi-ap", oApp.NTSBitmapFromFile("TREEVIEW", oApp.ChildImageDir & "\tr_open.png")) 'semi-ap semilavorato corrente
            ImageList1.Images.Add("lavo", oApp.NTSBitmapFromFile("TREEVIEW", oApp.ChildImageDir & "\chiaveinglese.png")) 'lavorazionr corrente
            trDiba.ImageList = ImageList1

            ' Consente di evidenziare in rosso esclusivamente il prefisso ***
            ' degli articoli DBCent non presenti nell'anagrafica Business Cube.
            trDiba.DrawMode = TreeViewDrawMode.OwnerDrawText

            pnRight.Width = 400

            'Chiamo lo script per inizializzare i controlli caricati con Source Extender
            NTSScriptExec("InitControls", Me, Nothing)

        Catch ex As Exception
            '-------------------------------------------------
            CLN__STD.GestErr(ex, Me, "")
            '-------------------------------------------------
        End Try
        InitControlsBeginEndInit(Me, True)
    End Sub



#Region "Toolbar"

    Public Overridable Sub tlbZoom_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles tlbZoom.ItemClick
        Dim oParam As New CLE__CLDP

        Try
            NTSCallStandardZoom()
        Catch ex As Exception
            '-------------------------------------------------
            CLN__STD.GestErr(ex, Me, "")
            '-------------------------------------------------
        End Try
    End Sub


    Public Overridable Sub tlbGuida_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles tlbGuida.ItemClick
        SendKeys.Send("{F1}")
    End Sub

    Public Overridable Sub tlbEsci_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles tlbEsci.ItemClick
        Try
            Me.Close()
        Catch ex As Exception
            '-------------------------------------------------
            CLN__STD.GestErr(ex, Me, "")
            '-------------------------------------------------
        End Try
    End Sub

    Public Overridable Sub tlbElabora_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles tlbElabora.ItemClick
        Try
            Elabora()
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, "")
        End Try
    End Sub
#End Region


#Region "Logica applicativa"

    Public Overridable Function Elabora() As Boolean
        Try
            trDiba.Nodes.Clear()

            If Not oCleIdbc.ElaboraDati() Then
                Return False
            End If

            VisualizzaDistinte()

            Return True

        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, "")
            Return False
        End Try
    End Function


    ''' <summary>
    ''' Costruzione della rappresentazione TreeView
    ''' </summary>
    Public Overridable Sub VisualizzaDistinte()

        trDiba.BeginUpdate()

        Try

            trDiba.Nodes.Clear()

            For Each oDistinta As HHDTO_distbas In oCleIdbc.olsDistinteBase

                If oDistinta.oCodiceDistinta Is Nothing Then
                    Continue For
                End If

                ' Creo il nodo radice.
                Dim oNodoRadice As New TreeNode(CreaTestoNodo(oDistinta.oCodiceDistinta))
                ' imposta immagine
                ImpostaImmagineNodo(oNodoRadice, oDistinta.oCodiceDistinta.BOM_UID)

                oNodoRadice.Tag = oDistinta.oCodiceDistinta

                trDiba.Nodes.Add(oNodoRadice)

                ' Raggruppo le relazioni per UID padre.
                Dim dizFigli As New Dictionary(Of String, List(Of HHDTO_movdis_row))(StringComparer.OrdinalIgnoreCase)

                For Each oRelazione As HHDTO_movdis_row In oDistinta.oMovdis

                    If Not dizFigli.ContainsKey(oRelazione.UID_Padre) Then

                        dizFigli.Add(
                            oRelazione.UID_Padre,
                            New List(Of HHDTO_movdis_row)
                        )

                    End If

                    dizFigli(oRelazione.UID_Padre).Add(oRelazione)

                Next

                ' Creo l'insieme degli UID presenti nel percorso corrente.
                Dim hsPercorso As New HashSet(Of String)(
                    StringComparer.OrdinalIgnoreCase
                )

                hsPercorso.Add(oDistinta.oCodiceDistinta.BOM_UID)

                ' Costruisco tutti i livelli.
                AggiungiNodiFigli(
                    oNodoRadice,
                    oDistinta.oCodiceDistinta.BOM_UID,
                    dizFigli,
                    hsPercorso
                )

            Next

        Finally
            trDiba.EndUpdate()
        End Try

    End Sub


    Public Overridable Sub AggiungiNodiFigli(
    ByVal oNodoPadre As TreeNode,
    ByVal strUidPadre As String,
    ByVal dizFigli As Dictionary(Of String, List(Of HHDTO_movdis_row)),
    ByVal hsPercorso As HashSet(Of String)
)

        If Not dizFigli.ContainsKey(strUidPadre) Then Return

        For Each oRelazione As HHDTO_movdis_row In dizFigli(strUidPadre)

            Dim strUidFiglio As String = oRelazione.UID_Figlio

            If hsPercorso.Contains(strUidFiglio) Then

                Throw New Exception(
                "Ciclo rilevato durante la costruzione del TreeView: " &
                strUidFiglio
            )

            End If

            ' --------------------------------------------------
            ' Creo il nodo del componente originale DBCent
            ' --------------------------------------------------
            Dim strTestoNodo As String =
            CreaTestoNodo(oRelazione.oCodiceFiglio) &
            " (Q.tà PZ = " &
            oRelazione.Quantita.ToString(
                "G",
                Globalization.CultureInfo.CurrentCulture
            ) &
            ")"

            Dim oNodoFiglio As New TreeNode(strTestoNodo)

            oNodoFiglio.Tag = oRelazione

            ImpostaImmagineNodo(oNodoFiglio,
                                oRelazione.UID_Figlio
                                )

            ' --------------------------------------------------
            ' Colorazione foglie LAMIERA
            ' --------------------------------------------------
            If oRelazione.UltimoLivello AndAlso
               oRelazione.oCodiceFiglio IsNot Nothing AndAlso
               String.Equals(Convert.ToString(oRelazione.oCodiceFiglio.CODE_CLASS_1).Trim(), "LAMIERA", StringComparison.OrdinalIgnoreCase) Then

                If oRelazione.AssociazioneMateriaPrimaRiuscita Then
                    oNodoFiglio.ForeColor = System.Drawing.Color.Green
                Else
                    oNodoFiglio.ForeColor = System.Drawing.Color.Red
                End If

            End If

            oNodoPadre.Nodes.Add(oNodoFiglio)

            ' --------------------------------------------------
            ' Se esiste una MP gestionale la aggiungo
            ' come ulteriore livello sotto la foglia
            ' --------------------------------------------------
            If oRelazione.oMateriaPrimaGestionale IsNot Nothing Then

                Dim oMP As HHDTO_articolo =
                oRelazione.oMateriaPrimaGestionale

                Dim strTestoMP As String =
                CreaTestoNodo(oMP) &
                " (Q.tà KG = " &
                oRelazione.QuantitaMateriaPrima.ToString(
                    "G",
                    Globalization.CultureInfo.CurrentCulture
                ) &
                ")"

                Dim oNodoMP As New TreeNode(strTestoMP)

                oNodoMP.Tag = oMP

                ' La materia prima gestionale utilizza
                ' direttamente l'immagine della materia prima.
                oNodoMP.ImageIndex = 0
                oNodoMP.SelectedImageIndex = 0

                oNodoFiglio.Nodes.Add(oNodoMP)

            End If

            ' --------------------------------------------------
            ' Continuo la ricostruzione originale
            ' solo se il componente non è una foglia
            ' --------------------------------------------------
            If Not oRelazione.UltimoLivello Then

                hsPercorso.Add(strUidFiglio)

                AggiungiNodiFigli(
                oNodoFiglio,
                strUidFiglio,
                dizFigli,
                hsPercorso
            )

                hsPercorso.Remove(strUidFiglio)

            End If

        Next

    End Sub


    Public Overridable Function CreaTestoNodo(ByVal oArticolo As HHDTO_articolo) As String

        If oArticolo Is Nothing Then
            Return "(Articolo non disponibile)"
        End If

        Dim strPrefisso As String = ""

        ' Aggiungo *** solamente agli articoli provenienti
        ' da DBCent che non risultano presenti in ARTICO.
        '
        ' Le materie prime gestionali vengono escluse.
        If Not oArticolo.IsMateriaPrimaGestionale AndAlso
            Not oArticolo.EsistenteInGestionale AndAlso
            Not String.IsNullOrWhiteSpace(Convert.ToString(oArticolo.CODE)) Then
            strPrefisso = "*** "
        End If

        Return strPrefisso & oArticolo.CODE & " - " & oArticolo.DESC1

    End Function


    ''' <summary>
    '''  Assegna l'immagine al nodo in base alla tipologia del componente (PF,SL,MP)
    ''' </summary>
    ''' <param name="oNodo"></param>
    ''' <param name="strUID"></param>
    Public Overridable Sub ImpostaImmagineNodo(ByVal oNodo As TreeNode, ByVal strUID As String)

        Dim tipo As HH_TipoComponente
        If Not oCleIdbc.TryGetTipoComponente(strUID, tipo) Then
            Throw New Exception("Tipologia non determinata per l'articolo UID: " & strUID)
        End If

        Select Case tipo
            Case HH_TipoComponente.PF, HH_TipoComponente.SL
                oNodo.ImageIndex = 1
                oNodo.SelectedImageIndex = 2
            Case HH_TipoComponente.MP
                oNodo.ImageIndex = 0
                oNodo.SelectedImageIndex = 0
            Case Else
                Throw New Exception("Tipologia componente non gestita per UID: " & strUID)
        End Select
    End Sub


    ''' <summary>
    ''' Aggiornamento immagine dei nodi 
    ''' </summary>
    ''' <param name="oNodo"></param>
    Public Overridable Sub AggiornaImmagineNodo(
    ByVal oNodo As TreeNode
)

        Try

            If oNodo Is Nothing Then Return

            ' --------------------------------------------------
            ' Materia prima aggiunta dal gestionale
            ' --------------------------------------------------
            If TypeOf oNodo.Tag Is HHDTO_articolo Then

                Dim oArticolo As HHDTO_articolo =
                DirectCast(oNodo.Tag, HHDTO_articolo)

                If oArticolo.IsMateriaPrimaGestionale Then

                    oNodo.ImageIndex = 0
                    oNodo.SelectedImageIndex = 0

                    Return

                End If

            End If

            ' --------------------------------------------------
            ' Recupero UID articolo originale
            ' --------------------------------------------------
            Dim strUID As String = ""

            If TypeOf oNodo.Tag Is HHDTO_articolo Then

                strUID =
                DirectCast(oNodo.Tag, HHDTO_articolo).BOM_UID

            ElseIf TypeOf oNodo.Tag Is HHDTO_movdis_row Then

                strUID =
                DirectCast(oNodo.Tag, HHDTO_movdis_row).UID_Figlio

            End If

            Dim tipo As HH_TipoComponente

            If Not oCleIdbc.TryGetTipoComponente(
            strUID,
            tipo
        ) Then
                Return
            End If

            Select Case tipo

                Case HH_TipoComponente.PF, HH_TipoComponente.SL

                    If oNodo.IsExpanded Then

                        oNodo.ImageIndex = 2
                        oNodo.SelectedImageIndex = 2

                    Else

                        oNodo.ImageIndex = 1
                        oNodo.SelectedImageIndex = 1

                    End If

                Case HH_TipoComponente.MP

                    oNodo.ImageIndex = 0
                    oNodo.SelectedImageIndex = 0

            End Select

        Catch ex As Exception

            CLN__STD.GestErr(ex, Me, oApp.InfoError)

        End Try

    End Sub


    ''' <summary>
    ''' Ridisegna il testo dei nodi non modificandone l'aspetto generale,
    ''' ma sovrapponendo in rosso i soli tre asterischi degli articoli mancanti.
    ''' </summary>
    Public Overridable Sub trDiba_DrawNode(ByVal sender As Object, ByVal e As DrawTreeNodeEventArgs) Handles trDiba.DrawNode

        ' Recupero l'articolo associato al nodo.
        ' I nodi radice hanno direttamente HHDTO_articolo nel Tag.
        ' I nodi figli hanno HHDTO_movdis_row nel Tag.

        Dim oArticolo As HHDTO_articolo = TryCast(e.Node.Tag, HHDTO_articolo)

        If oArticolo Is Nothing Then

            Dim oRelazione As HHDTO_movdis_row = TryCast(e.Node.Tag, HHDTO_movdis_row)
            If oRelazione IsNot Nothing Then
                oArticolo = oRelazione.oCodiceFiglio
            End If

        End If

        ' Verifico se si tratta di un articolo mancante.

        Dim bArticoloMancante As Boolean =
                                        oArticolo IsNot Nothing AndAlso
                                        Not oArticolo.IsMateriaPrimaGestionale AndAlso
                                        Not oArticolo.EsistenteInGestionale AndAlso
                                        Not String.IsNullOrWhiteSpace(Convert.ToString(oArticolo.CODE))

        ' Se l'articolo esiste, utilizzo il disegno standard.

        If Not bArticoloMancante Then
            e.DrawDefault = True
            Return
        End If

        ' --------------------------------------------------
        ' Disegno personalizzato per gli articoli mancanti.
        ' --------------------------------------------------

        e.DrawDefault = False

        Dim oFont As Font =
        If(e.Node.NodeFont, trDiba.Font)

        ' Mantengo il colore originale del nodo.
        ' Questo è importante per non perdere la colorazione
        ' verde/rossa già prevista per le foglie LAMIERA.

        Dim oColoreTesto As Color = e.Node.ForeColor

        If oColoreTesto.IsEmpty Then
            oColoreTesto = trDiba.ForeColor
        End If

        ' Gestione della selezione del nodo.

        If (e.State And TreeNodeStates.Selected) =
        TreeNodeStates.Selected Then

            oColoreTesto = SystemColors.HighlightText

        End If

        Dim oFlags As TextFormatFlags =
        TextFormatFlags.Left Or
        TextFormatFlags.VerticalCenter Or
        TextFormatFlags.SingleLine Or
        TextFormatFlags.NoPrefix Or
        TextFormatFlags.NoPadding

        ' Disegno l'intero testo utilizzando il colore originale.

        TextRenderer.DrawText(
                e.Graphics,
                e.Node.Text,
                oFont,
                e.Bounds,
                oColoreTesto,
                oFlags
            )

        ' Calcolo la larghezza occupata dai tre asterischi.

        Dim oDimensione As Size = TextRenderer.MeasureText(
                    e.Graphics,
                    "***",
                    oFont,
                    New Size(Integer.MaxValue, e.Bounds.Height),
                    oFlags Or TextFormatFlags.NoPadding
                )

        ' Definisco l'area in cui ridisegnare gli asterischi.

        Dim oAreaAsterischi As New Rectangle(
                e.Bounds.X,
                e.Bounds.Y,
                oDimensione.Width + 2,
                e.Bounds.Height
            )

        ' Ridisegno esclusivamente gli asterischi in rosso.

        TextRenderer.DrawText(
                    e.Graphics,
                    "***",
                    oFont,
                    oAreaAsterischi,
                    Color.Red,
                    oFlags
                )

    End Sub

    Public Overridable Sub tlbEspandiTutto_ItemClick(sender As Object, e As ItemClickEventArgs) Handles tlbEspandiTutto.ItemClick
        Try
            trDiba.ExpandAll()
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, oApp.InfoError)
        End Try
    End Sub

    Public Overridable Sub tlbCollassaTutto_ItemClick(sender As Object, e As ItemClickEventArgs) Handles tlbCollassaTutto.ItemClick
        Try
            trDiba.CollapseAll()
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, oApp.InfoError)
        End Try
    End Sub

    Public Overridable Sub tlbImporta_ItemClick(sender As Object, e As ItemClickEventArgs) Handles tlbImporta.ItemClick
        Try
ChiediData:
            Dim strData As String = oApp.InputBoxNew("Data inizio validità distinte", Now.Date.ToString)
            If strData.Trim = "" Then GoTo ChiediData

            oCleIdbc.DataInizioValiditaImportazione = NTSCDate(strData)

            If Not oCleIdbc.ImportaDistinte() Then
                Return
            End If

            oApp.MsgBoxInfo("Importazione completata con successo.")
        Catch ex As Exception
            CLN__STD.GestErr(ex, Me, oApp.InfoError)
        End Try
    End Sub
#End Region


End Class
