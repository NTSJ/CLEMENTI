
''' <summary>
''' Rappresenta la distinta base di un articolo padre, con i suoi componenti e le date di validità.
''' rispetta la struttura della tabelal MOVDIS dell'ERP.
''' </summary>
Imports System.Data
Imports NTSInformatica.CLN__STD

Public Class HHDTO_distinteERP
    Inherits DTO__BASE

    ''' <summary>
    ''' Articolo padre della distinta ERP
    ''' </summary>
    Public Property oArticoloPadre As HHDTO_articolo

    ''' <summary>
    ''' Elenco dei componenti diretti della distinta
    ''' </summary>
    Public Property olsComponenti As New List(Of HHDTO_movdis_row)

    ''' <summary>
    ''' Data inizio validità della distinta
    ''' </summary>
    Public Property DataInizioValidita As Date

    ''' <summary>
    ''' Data fine validità della distinta
    ''' </summary>
    Public Property DataFineValidita As Date

End Class

