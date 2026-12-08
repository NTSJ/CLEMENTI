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

End Class
