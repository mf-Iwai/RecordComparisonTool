Imports Windows.Media.Devices

Public Class frmSelectTable


#Region "グローバル変数"
    ''' <summary>
    ''' コントロールクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllControl As classlControl
#End Region

#Region "プロパティ"

#End Region

#Region "コンストラクタ"
    Public Sub New(ByRef pmrcllControl As classlControl)

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        Dim intReturn As Integer = csINTFunction_Error

        CllControl = pmrcllControl
        intReturn = MIntInitialize()
        If intReturn <> csINTFunction_Ok Then
            'なにか書きます　畔柳
        End If
    End Sub


    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

#End Region

#Region "イベント"
    '初期化イベント
    Private Function MIntInitialize() As Integer

        Dim intReturn As Integer = csINTFunction_Error
        Dim cllIris As classlDBConnection_Iris
        Dim lstSchema As New List(Of String)

        Try
            cllIris = CllControl.PFRmConnectionPanel_Before.PCLlIris
            cllIris.MIntGetSchema(lstSchema)

            'スキーマコンボボックスをクリア
            cmbSchema.Items.Clear()

            'スキーマコンボボックスを再設定
            For Each strSchema As String In lstSchema
                cmbSchema.Items.Add(strSchema)
            Next

            intReturn = csINTFunction_Error

        Catch ex As Exception
            Return intReturn
        End Try

        Return intReturn
    End Function

    ''' <summary>
    ''' 確定
    ''' </summary>
    Private Sub cmdDone_Click(sender As Object, e As EventArgs) Handles cmdDone.Click
        Me.Close()
    End Sub

    ''' <summary>
    ''' 閉じる
    ''' </summary>
    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click
        Me.Close()
    End Sub


    ''' <summary>
    ''' スキーマ選択
    ''' </summary>
    Private Sub cmbSchema_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSchema.SelectedIndexChanged
        Dim cllIris As classlDBConnection_Iris
        Dim lstTables As New List(Of String)
        Dim strTargetSchema As String
        Dim strTableName As String


        strTargetSchema = CType(sender, System.Windows.Forms.ComboBox).Text
        cllIris = CllControl.PFRmConnectionPanel_Before.PCLlIris
        cllIris.MIntGetSchemaTable(lstTables, strTargetSchema)

        lstTable.Items.Clear()

        For Each strTableName In lstTables

            'テーブル名にはスキーマ名が入っている場合除外して登録する
            If strTableName.IndexOf(".") >= 0 Then
                strTableName = strTableName.Split("."c)(1)
            End If

            'コンボボックスに追加
            lstTable.Items.Add(strTableName)

        Next
    End Sub

    ''' <summary>
    ''' 全選択
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub cmdAllAdd_Click(sender As Object, e As EventArgs) Handles cmdAllAdd.Click

        For Each item In lstTable.Items
            ' すでに存在していない場合だけ追加
            If Not lstTargetTable.Items.Contains(item) Then
                lstTargetTable.Items.Add(item)
            End If
        Next
    End Sub

    ''' <summary>
    ''' 単一選択
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub cmdSingleAdd_Click(sender As Object, e As EventArgs) Handles cmdSingleAdd.Click

        For Each item In lstTable.SelectedItems
            ' すでに存在していない場合だけ追加
            If Not lstTargetTable.Items.Contains(item) Then
                lstTargetTable.Items.Add(item)
            End If
        Next
    End Sub

    ''' <summary>
    ''' 全削除
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub cmdAllDelete_Click(sender As Object, e As EventArgs) Handles cmdAllDelete.Click
        lstTargetTable.Items.Clear()
    End Sub

    ''' <summary>
    ''' 単一削除
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub cmdSingleDelete_Click(sender As Object, e As EventArgs) Handles cmdSingleDelete.Click
        Dim lstTemp As New List(Of Object)

        '削除対象をリストアップ
        For Each item In lstTargetTable.SelectedItems
            lstTemp.Add(item)
        Next

        '削除
        For Each item In lstTemp
            lstTargetTable.Items.Remove(item)
        Next
    End Sub

#End Region
End Class