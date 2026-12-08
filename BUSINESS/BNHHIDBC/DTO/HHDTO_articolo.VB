Imports System.Data
Imports NTSInformatica.CLN__STD

Public Class HHDTO_articolo
    Inherits DTO__BASE

    Public Property BOM_UID As String
    Public Property CODE As String
    Public Property DESC1 As String
    Public Property UM As String

    Public Property MATERIAL As String
    Public Property DESC3 As String
    Public Property DESC4 As String
    Public Property DESC5 As String
    Public Property CODE_CLASS_1 As String
    Public Property WEIGHT As Decimal

    ' Identifica un articolo MP aggiunto da gestionale
    Public Property IsMateriaPrimaGestionale As Boolean

    ''' <summary>
    ''' Indica se l'articolo proveniente da DBCent è presente
    ''' nell'anagrafica articoli di Business.
    ''' Per le MP gestionali aggiunte successivamente il valore non viene utilizzato.
    ''' </summary>
    Public Property EsistenteInGestionale As Boolean

End Class
