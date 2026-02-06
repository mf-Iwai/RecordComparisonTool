''' <summary>
''' データコントロールクラス
''' </summary>
''' <remarks></remarks>
Public Class classlDataControl
#Region "宣言"
    ''' <summary>
    ''' テーブル名
    ''' </summary>
    ''' <remarks></remarks>
    Private StrDataControl_TableName As String
    ''' <summary>
    ''' 選択データグリッドビュー名
    ''' </summary>
    ''' <remarks></remarks>
    Private StrDataControl_SelectedDataGridViewName As String
    ''' <summary>
    ''' データグリッドビュー(前)
    ''' </summary>
    ''' <remarks></remarks>
    Private DgvDataControl_BeforeRecord As DataGridView
    ''' <summary>
    ''' データグリッドビュー(後)
    ''' </summary>
    ''' <remarks></remarks>
    Private DgvDataControl_AfterRecord As DataGridView
    ''' <summary>
    ''' 主キー
    ''' </summary>
    ''' <remarks></remarks>
    Private DicDataControl_PrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo)
    ''' <summary>
    ''' テーブル情報（前）
    ''' </summary>
    ''' <remarks></remarks>
    Private DicDataControl_BeforeTableList As Dictionary(Of String, classlTableInfo)
    ''' <summary>
    ''' テーブル情報（後）
    ''' </summary>
    ''' <remarks></remarks>
    Private DicDataControl_AfterTableList As Dictionary(Of String, classlTableInfo)

    ''' <summary>
    ''' 差分列リスト
    ''' </summary>
    ''' <remarks></remarks>
    Private LstDataControl_DifferenceColumn As List(Of String)
#End Region

#Region "コンストラクター"
    ''' <summary>
    ''' 新規オブジェクト インスタンスを作成します。
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        DicDataControl_PrimaryKey = New Dictionary(Of String, classlPrimaryKeyInfo)
        LstDataControl_DifferenceColumn = New List(Of String)
    End Sub

    ''' <summary>
    ''' インスタンスを解放します。
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub Finalize()
        DicDataControl_PrimaryKey = Nothing
        LstDataControl_DifferenceColumn = Nothing

        MyBase.Finalize()
    End Sub
#End Region

#Region "プロパティ"
    ''' <summary>
    ''' テーブル名
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PSTrTableName As String
        Get
            Return StrDataControl_TableName
        End Get
        Set(ByVal value As String)
            StrDataControl_TableName = value
        End Set
    End Property
    ''' <summary>
    ''' 選択データグリッドビュー名
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PSTrSelectedDataGridViewName As String
        Get
            Return StrDataControl_SelectedDataGridViewName
        End Get
        Set(ByVal value As String)
            StrDataControl_SelectedDataGridViewName = value
        End Set
    End Property
    ''' <summary>
    ''' データグリッドビュー(前)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDGvBeforeRecord As DataGridView
        Get
            Return DgvDataControl_BeforeRecord
        End Get
        Set(ByVal value As DataGridView)
            DgvDataControl_BeforeRecord = value
        End Set
    End Property
    ''' <summary>
    ''' データグリッドビュー(後)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDGvAfterRecord As DataGridView
        Get
            Return DgvDataControl_AfterRecord
        End Get
        Set(ByVal value As DataGridView)
            DgvDataControl_AfterRecord = value
        End Set
    End Property
    ''' <summary>
    ''' 主キー
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDIcPrimaryKeyInfo As Dictionary(Of String, classlPrimaryKeyInfo)
        Get
            Return DicDataControl_PrimaryKey
        End Get
        Set(ByVal value As Dictionary(Of String, classlPrimaryKeyInfo))
            DicDataControl_PrimaryKey = value
        End Set
    End Property

    ''' <summary>
    ''' テーブル情報（前）
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDIcBeforeTableList As Dictionary(Of String, classlTableInfo)
        Get
            Return DicDataControl_BeforeTableList
        End Get
        Set(ByVal value As Dictionary(Of String, classlTableInfo))
            DicDataControl_BeforeTableList = value
        End Set
    End Property

    ''' <summary>
    ''' テーブル情報（後）
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDIcAfterTableList As Dictionary(Of String, classlTableInfo)
        Get
            Return DicDataControl_AfterTableList
        End Get
        Set(ByVal value As Dictionary(Of String, classlTableInfo))
            DicDataControl_AfterTableList = value
        End Set
    End Property

    ''' <summary>
    ''' 差分列リスト
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PLStDifferenceColumn As List(Of String)
        Get
            Return LstDataControl_DifferenceColumn
        End Get
        Set(ByVal value As List(Of String))
            LstDataControl_DifferenceColumn = value
        End Set
    End Property
#End Region
End Class
