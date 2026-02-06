Imports System.Diagnostics.Eventing
Imports InterSystems.Data.IRISClient

Public Class frmComparison

#Region "定数"
    'バックグラウンド処理
    '結果キー
    Private Const csStrMaster_BgResult_Key_Record As String = "Record"
    Private Const csStrMaster_BgResult_Key_Table As String = "Table"
#End Region

#Region "グローバル変数"
    ''' <summary>
    ''' コントロールクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllControl As classlControl
    ''' <summary>
    ''' データコントロールクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllDataControl As classlDataControl
    ''' <summary>
    ''' アウトプットクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllOutput As classlOutput
    ''' <summary>
    ''' 選択セル情報値
    ''' </summary>
    ''' <remarks></remarks>
    Private StrMaster_SelectedCellDataValue As String
    ''' <summary>
    ''' 確認済みレコード数
    ''' </summary>
    ''' <remarks></remarks>
    Private LngMaster_CheckedRecordCount As Long
    ''' <summary>
    ''' 合計レコード数
    ''' </summary>
    ''' <remarks></remarks>
    Private LngMaster_TotalRecordCount As Long
    ''' <summary>
    ''' 差分テーブルフラグ
    ''' </summary>
    ''' <remarks></remarks>
    Private BlnMaster_DiffTableFlg As Boolean
    ''' <summary>
    ''' 差分レコードフラグ
    ''' </summary>
    ''' <remarks></remarks>
    Private BlnMaster_DiffRecordFlg As Boolean
    ''' <summary>
    ''' テーブル確認済みフラグ
    ''' </summary>
    ''' <remarks></remarks>
    Private BlnMaster_TableCheckedFlg As Boolean
    ''' <summary>
    ''' 選択されていたテーブル行
    ''' </summary>
    ''' <remarks></remarks>
    Private IntMaster_TableSelectedRow As Integer
    ''' <summary>
    ''' 比較キー選択画面でキー選択・変更されたフラグ
    ''' </summary>
    ''' <remarks></remarks>
    Private BlnMaster_KeySettingEditFlg As Boolean

#Region "フォームサイズ"
    ''' <summary>
    ''' フォーム高さ
    ''' </summary>
    ''' <remarks></remarks>
    Private IntMaster_Frm_Height As Integer
    ''' <summary>
    ''' レコード1高さ
    ''' </summary>
    ''' <remarks></remarks>
    Private IntMaster_Dgv1_Height As Integer
#End Region

#End Region

#Region "コンストラクタ"
    Public Sub New(ByRef pmrcllControl As classlControl)

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        CllControl = pmrcllControl
        CllDataControl = New classlDataControl
        CllOutput = New classlOutput(CllControl)
        CllOutput.PPRbProgressBarToExcelControl = prbBackground

        '差分テーブルフラグOFF
        BlnMaster_DiffTableFlg = False
        'テーブル確認済みフラグOFF
        BlnMaster_TableCheckedFlg = False
        '中断メッセージ：非表示
        lblBreakMessage.Visible = False

        'フォーム高さを退避
        IntMaster_Frm_Height = Me.Height
        'レコード1高さを設定
        dgvRecord1.Height = splRecord.Location.Y
        'レコード1高さを退避
        IntMaster_Dgv1_Height = dgvRecord1.Height

    End Sub

    ''' <summary>
    ''' インスタンスを解放します。
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub Finalize()
        CllControl = Nothing
        CllDataControl = Nothing
        CllOutput = Nothing

        MyBase.Finalize()
    End Sub
#End Region

#Region "イベント"
    ''' <summary>
    ''' 画面表示
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub frmComparison_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Dim intReturn As Integer

        With CllControl
            'マスタ名
            txtSchemaName.Text = .PSTrSchemaName
            'テーブル表示
            intReturn = MIntDisplayTable()
            If intReturn = csINTFunction_Error Then
                Return
            End If
        End With
    End Sub

    ''' <summary>
    ''' 閉じるボタン クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        DialogResult = DialogResult.OK
        'バックグラウンド処理のキャンセル要求
        Call bgwBackground.CancelAsync()

        'TRMC-xxxx-xxx 2026/01/20 ctc畔柳（機能追加：Man・Go！対応）
        'DataTableなどはクリアする
        CllControl.PDIcBeforeTableList = Nothing
        CllControl.PDIcAfterTableList = Nothing
        'TRMC-xxxx-xxx

        Close()
    End Sub

    '##S EMC-1012-014 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    ''' <summary>
    ''' 主キー選択画面 クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvKeySettings_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles dgvKeySettings.CellMouseClick
        If e.ColumnIndex = 0 Then BlnMaster_KeySettingEditFlg = True
    End Sub

    ''' <summary>
    ''' テーブル一覧画面　セル変更イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvTable_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvTable.CurrentCellDirtyStateChanged
        If dgvTable.IsCurrentCellDirty = True Then
            If fraKeySettings.Visible = False Then
                dgvTable.CommitEdit(DataGridViewDataErrorContexts.Commit)
                Call dgvTable_SelectionChanged(Nothing, Nothing)
            End If
        End If
    End Sub

    ''' <summary>
    ''' テーブル一覧画面　セル値検証イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvTable_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles dgvTable.RowValidating

        If BlnMaster_KeySettingEditFlg = True AndAlso fraKeySettings.Visible = True AndAlso dgvTable.Focused = True Then
            'キー選択画面が表示されている状態でテーブル移動を行った場合

            If MsgBox("キー選択内容を破棄して別のテーブルへ移動しますか？", vbYesNo, "MdbComparisonTool") = MsgBoxResult.No Then
                e.Cancel = True
                Exit Sub
            End If
            BlnMaster_KeySettingEditFlg = False
            Call MSubKeySelectionMode(False)
        End If
    End Sub

    ''' <summary>
    ''' 全選択／全選択解除ボタン　クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelectAll.Click, cmdUnSelectAll.Click
        Dim blnActiveFlg As Boolean = False
        If cmdSelectAll.Name = CType(sender, Button).Name Then blnActiveFlg = True
        For intRow As Integer = 0 To dgvKeySettings.Rows.Count - 1
            dgvKeySettings.Rows(intRow).Cells(clmSelectBox.Index).Value = blnActiveFlg
        Next
    End Sub

    ''' <summary>
    ''' 選択終了ボタン
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdDone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDone.Click

        BlnMaster_KeySettingEditFlg = False

        Dim strAddKey As String = ""
        Dim DicSelectedKey As New Dictionary(Of String, String)
        For intRow As Integer = 0 To dgvKeySettings.Rows.Count - 1
            If CType(dgvKeySettings.Rows(intRow).Cells(clmSelectBox.Index).Value.ToString, Boolean) = True Then
                strAddKey = dgvKeySettings.Rows(intRow).Cells(clmFieldName.Index).Value.ToString
                DicSelectedKey.Add(strAddKey, strAddKey)
            End If
        Next

        If DicSelectedKey.Count > 0 Then
            dgvKeySettings.Rows.Clear()
            Dim cmbDataGridView As DataGridViewComboBoxCell = CType(dgvTable.SelectedRows.Item(0).Cells(clmPrimaryKey.Index), DataGridViewComboBoxCell)
            If cmbDataGridView.Items.Contains(csSTrComparisonTarget_CustomKey) = False Then
                cmbDataGridView.Items.Insert(0, csSTrComparisonTarget_CustomKey)
            End If
            cmbDataGridView.Value = csSTrComparisonTarget_CustomKey
            Dim strTableName As String = dgvTable.SelectedRows.Item(0).Cells(clmTableName.Index).Value.ToString
            CllControl.PDIcBeforeTableList(strTableName).PDIcCustomKey = DicSelectedKey
            If CllControl.PBLnMaintenanceMode = True Then
                'メンテナンスモードの場合はキー選択画面を表示したままにする。

                '##S TRMC-9999-000 2025/08 ctc)畔柳（Man・Go！用カスタマイズ）　※ComparisonSettingsがないためコメントアウト
                'CllControl.PCLlComparisonSettings.PSTrSchemaName = txtMasterName.Text
                'CllControl.PCLlComparisonSettings.PSTrTableName = dgvTable.SelectedRows.Item(0).Cells(clmTableName.Index).Value.ToString
                'CllControl.PCLlComparisonSettings.PDIcCustomUniqueKey = DicSelectedKey
                '##E TRMC-9999-000 
            Else
                'メンテナンスモード以外の場合はキー選択画面を閉じて、比較を行う。
                Call MSubKeySelectionMode(False)
                Call dgvTable_SelectionChanged(Nothing, Nothing)
            End If
        Else
            MsgBox("比較キーが指定されていません。比較キーを指定してください。", vbOKOnly)
        End If

    End Sub
    '##E EMC-1012-014

    ''' <summary>
    ''' テーブル一覧 選択変更
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvTable_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvTable.SelectionChanged

        Dim intReturn As Integer
        Dim strTableName As String

        '相違のみチェックボックスOFF
        chkRecordDiffer.Checked = False

        With dgvTable.SelectedRows
            'テーブルの件数を確認
            If .Count = 0 Then
                '0件の場合

                'レコードをクリアする
                Call dgvRecord1.Columns.Clear()
                Call dgvRecord2.Columns.Clear()
            Else
                '上記以外

                '##S EMC-1012-015 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                IntMaster_TableSelectedRow = dgvTable.CurrentRow.Index
                '##E EMC-1012-015 
                'テーブル名取得
                strTableName = .Item(0).Cells(clmTableName.Index).Value.ToString
                'レコード表示()
                intReturn = MIntDisplayRecord(strTableName)
            End If
        End With

    End Sub

    ''' <summary>
    ''' 画面読込
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub frmComparison_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'データコントロールの設定
        With CllDataControl
            .PDGvBeforeRecord = dgvRecord1
            .PDGvAfterRecord = dgvRecord2
        End With

        'データグリッドビューの設定
        '読み取り専用
        dgvRecord1.ReadOnly = True
        dgvRecord2.ReadOnly = True
        '##S EMC-1012-016 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
        '##        dgvTable.ReadOnly = True

        'テーブル表示説明
        lblDefault.BackColor = CLlBackColor_Default
        lblDefault.ForeColor = CLlForeColor_Default
        lblDifference.BackColor = CLlBackColor_Difference
        lblDifference.ForeColor = CLlForeColor_Difference
        lblNoPrimaryKey.BackColor = CLlBackColor_NoPrimaryKey
        lblNoPrimaryKey.ForeColor = CLlForeColor_NoPrimaryKey
        '##E EMC-1012-016

        'バックグラウンド処理の設定
        With bgwBackground
            '進行状況表示処理の有効
            .WorkerReportsProgress = True
            '途中キャンセルの有効
            .WorkerSupportsCancellation = True
        End With

    End Sub

    ''' <summary>
    ''' バックグラウンド処理中断
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdBackCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdBackCancel.Click

        'バックグラウンド処理のキャンセル要求
        Call bgwBackground.CancelAsync()

        '非活性
        cmdBackCancel.Enabled = False

    End Sub

    ''' <summary>
    ''' レコード差分のみ表示切替
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub chkRecordDiffer_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkRecordDiffer.CheckedChanged

        Dim intReturn As Integer
        Dim blnCheck As Boolean = chkRecordDiffer.Checked

        '描画停止処理
        Call MSubSetDataGridViewSuspend()

        'レコード表示設定処理
        'テーブル(前)
        intReturn = MIntSetVisivleRecord(dgvRecord1, blnCheck)
        'テーブル(後)
        intReturn = MIntSetVisivleRecord(dgvRecord2, blnCheck)

        '描画開始処理
        Call MSubSetDataGridViewResume()

    End Sub

    ''' <summary>
    ''' テーブル差分のみ表示切替
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub chkTableDiffer_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkTableDiffer.CheckedChanged

        Dim intReturn As Integer
        Dim blnCheck As Boolean = chkTableDiffer.Checked

        '描画停止処理
        Call MSubSetDataGridViewSuspend()

        'テーブル表示設定処理
        intReturn = MIntSetVisivleTable(dgvTable, blnCheck)

        '描画開始処理
        Call MSubSetDataGridViewResume()

    End Sub

    ''' <summary>
    ''' レコード セルダブルクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvRecord1.CellDoubleClick, dgvRecord2.CellDoubleClick

        Dim dgvTarget As DataGridView = CType(sender, DataGridView)
        Dim intRowIndex As Integer = e.RowIndex
        Dim intColIndex As Integer = e.ColumnIndex


        '選択位置確認
        If intRowIndex = -1 OrElse intColIndex = -1 Then
            '処理終了
            Exit Sub
        End If

        '選択データグリッドビュー名を取得
        CllDataControl.PSTrSelectedDataGridViewName = dgvTarget.Name

        '内容詳細画面オープン処理
        Call MSubOpenDataInfo()

    End Sub

    ''' <summary>
    ''' レコード　セルフォーマッティング
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord_CellFormatting(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellFormattingEventArgs) Handles dgvRecord1.CellFormatting, dgvRecord2.CellFormatting

        Dim dgvTarget As DataGridView = CType(sender, DataGridView)
        Dim intRowIndex As Integer = CInt(e.RowIndex)
        Dim intColIndex As Integer
        Dim intMaxColIndex As Integer
        Dim strValue As String

        '差分判定列を確認
        With dgvTarget.Rows(intRowIndex)
            '設定値取得
            strValue = .Cells(csSTRFieldName_DifferenceStatus).Value.ToString
            '設定値確認
            If strValue <> vbNullString Then
                '空でない場合
                If Mid(strValue, 1, 1) = csSTRDifferenceStatus_Nothing Then
                    '【背景色】相手なし
                    .DefaultCellStyle.BackColor = CLlBackColor_Nothing
                Else
                    '【背景色】差分あり
                    .DefaultCellStyle.BackColor = CLlBackColor_Difference

                    '列数を取得
                    intMaxColIndex = dgvTarget.Columns.Count - 2
                    '1列ずつ読み込む
                    For intColIndex = 0 To intMaxColIndex
                        If Mid(strValue, intColIndex + 1, 1) = csSTRDifferenceStatus_Difference Then
                            '太文字
                            Dim OldFont As Font = dgvTarget.Font
                            .Cells(intColIndex).Style.Font = New Font(OldFont, OldFont.Style Or FontStyle.Bold)
                            '赤文字
                            .Cells(intColIndex).Style.ForeColor = CLlForeColor_Difference
                        End If
                    Next intColIndex
                End If
            End If
        End With

    End Sub

    ''' <summary>
    ''' レコード　セルマウスダウン
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord_CellMouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles dgvRecord1.CellMouseDown, dgvRecord2.CellMouseDown

        Dim dgvTarget As DataGridView = CType(sender, DataGridView)
        Dim intRowIndex As Integer
        Dim intColIndex As Integer

        '右クリック時のみ処理
        If e.Button = MouseButtons.Right Then
            '右クリックセルを取得
            intRowIndex = e.RowIndex
            intColIndex = e.ColumnIndex
            With dgvTarget
                '選択位置確認
                If intRowIndex = -1 OrElse intColIndex = -1 Then
                    '行、または、列の場合

                    '右クリックメニューなし
                    .ContextMenuStrip = Nothing
                    Exit Sub
                Else
                    '上記以外

                    '右クリックメニュー設定
                    .ContextMenuStrip = cmsRightClickMenu
                    '選択セルを解除
                    Call .ClearSelection()
                    '右クリックセルを選択セルに設定
                    .Rows(intRowIndex).Cells(intColIndex).Selected = True

                    '【内容詳細表示】設定
                    '選択データグリッドビュー名を取得
                    CllDataControl.PSTrSelectedDataGridViewName = .Name

                    '【データコピー】設定
                    '選択セル情報値を取得
                    StrMaster_SelectedCellDataValue = .SelectedCells(0).Value.ToString
                End If
            End With
        End If
    End Sub

    ''' <summary>
    ''' 右クリックメニュー　内容詳細表示
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DataInfo_ToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles 内容詳細表示ToolStripMenuItem.Click

        '内容詳細画面オープン処理
        Call MSubOpenDataInfo()

    End Sub

    ''' <summary>
    ''' 右クリックメニュー　データコピー
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DataCopy_ToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles データコピーToolStripMenuItem.Click

        'クリップボードに文字列をコピー
        Call Clipboard.SetText(StrMaster_SelectedCellDataValue)

    End Sub

    ''' <summary>
    ''' セル選択　データ２→データ１
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdSelTo1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdSelTo1.Click

        Dim intReturn As Integer
        Dim cmdTarget As Button = CType(sender, Button)

        'セル選択　開始処理
        Call MSubWaitButtonStart(cmdTarget)
        'カレントセル設定処理
        intReturn = MIntSettingCurrentCell(dgvRecord1, dgvRecord2)
        'セル選択　終了処理
        Call MSubWaitButtonEnd(cmdTarget)

    End Sub

    ''' <summary>
    ''' セル選択　データ１→データ２
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdSelTo2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdSelTo2.Click

        Dim intReturn As Integer
        Dim cmdTarget As Button = CType(sender, Button)

        'セル選択　開始処理
        Call MSubWaitButtonStart(cmdTarget)
        'カレントセル設定処理
        intReturn = MIntSettingCurrentCell(dgvRecord2, dgvRecord1)
        'セル選択　終了処理
        Call MSubWaitButtonEnd(cmdTarget)

    End Sub

    ''' <summary>
    ''' 結果出力　クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdResult_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdDiffResult.Click

        Dim intReturn As Integer
        Dim strProcessName As String = "差分結果出力処理"

        '処理開始時フォーム設定処理
        Call MSubSetFrmStart()

        Try
            '差分結果Excel出力処理
            intReturn = CllOutput.MINtOutputDiffResultExcel(CllDataControl)
            '結果確認
            Select Case intReturn
                Case csINTFunction_Ok
                    '正常終了

                    '正常終了メッセージ表示処理
                    Call MSUbDisplayOkMessage(strProcessName)

                Case csINTFunction_NoRecord
                    'レコードなし

                    'レコードなしメッセージ表示処理
                    Call MSUbDisplayNoRecordMessage(strProcessName)

                Case csINTFunction_End
                    '処理済み

                    '処理済みメッセージ表示処理
                    Call MSUbDisplayEndMessage(strProcessName)

                Case Else
                    '上記以外
                    'なにもしない
            End Select
        Catch ex As Exception

            '例外メッセージ表示処理
            Call MSUbDisplayExceptionMessage(ex)
        End Try

        '処理終了時フォーム設定処理
        Call MSubSetFrmEnd()
    End Sub

    ''' <summary>
    ''' 証明出力　クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdCertificate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCertificate.Click

        Dim intReturn As Integer
        Dim strProcessName As String = "証明書出力処理"

        '処理開始時フォーム設定処理
        Call MSubSetFrmStart()

        Try
            '証明書出力処理
            intReturn = CllOutput.MINtOutputCertificateCsv()
            '結果確認
            Select Case intReturn
                Case csINTFunction_Ok
                    '正常終了

                    '正常終了メッセージ表示処理
                    Call MSUbDisplayOkMessage(strProcessName)

                Case csINTFunction_End
                    '処理済み

                    '処理済みメッセージ表示処理
                    Call MSUbDisplayEndMessage(strProcessName)

                Case Else
                    '上記以外
                    'なにもしない
            End Select
        Catch ex As Exception

            '例外メッセージ表示処理
            Call MSUbDisplayExceptionMessage(ex)
        End Try

        '処理終了時フォーム設定処理
        Call MSubSetFrmEnd()
    End Sub

    '##S EMC-1012-017 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    ''' <summary>
    ''' データ一覧画面1　列幅変更イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord1_ColumnWidthChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewColumnEventArgs) Handles dgvRecord1.ColumnWidthChanged
        'グリッド同期が有効な場合、同一インデックスのセル幅を同期させる。
        If chkGridSynchronization.Checked = True Then
            dgvRecord2.Columns.Item(e.Column.Index).Width = e.Column.Width
        End If
    End Sub

    ''' <summary>
    ''' データ一覧画面2　列幅変更イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord2_ColumnWidthChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewColumnEventArgs) Handles dgvRecord2.ColumnWidthChanged
        'グリッド同期が有効な場合、同一インデックスのセル幅を同期させる。
        If chkGridSynchronization.Checked = True Then
            dgvRecord1.Columns.Item(e.Column.Index).Width = e.Column.Width
        End If
    End Sub

    ''' <summary>
    ''' データ一覧画面1　スクロールイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord1_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles dgvRecord1.Scroll
        'グリッド同期が有効な場合、水平スクロールバーも同期させる
        If chkGridSynchronization.Checked = True AndAlso e.ScrollOrientation = ScrollOrientation.HorizontalScroll Then
            dgvRecord2.HorizontalScrollingOffset = e.NewValue
        End If
    End Sub

    ''' <summary>
    ''' データ一覧画面2　スクロールイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord2_Scroll(ByVal sender As Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles dgvRecord2.Scroll
        'グリッド同期が有効な場合、水平スクロールバーも同期させる
        If chkGridSynchronization.Checked = True AndAlso e.ScrollOrientation = ScrollOrientation.HorizontalScroll Then
            dgvRecord1.HorizontalScrollingOffset = e.NewValue
        End If
    End Sub
    '##E EMC-1012-017

    ''' <summary>
    ''' レコード1　サイズ変更
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub dgvRecord1_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgvRecord1.SizeChanged
        'レコード1高さを退避
        IntMaster_Dgv1_Height = dgvRecord1.Height
    End Sub

    ''' <summary>
    ''' フォーム　サイズ変更
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub frmComparison_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged
        Dim intHeightDiff As Integer = CInt((Me.Height - IntMaster_Frm_Height) / 2)
        Dim intHeightCenter As Integer = CInt((Me.Height - 50) / 2)
        Dim intSetHeight As Integer = IntMaster_Dgv1_Height + intHeightDiff

        '小さくする場合は半分にする
        If intHeightDiff < 0 Then
            intSetHeight = intHeightCenter
        End If

        'レコード1高さを変更
        dgvRecord1.Height = intSetHeight

        'フォーム高さを退避
        IntMaster_Frm_Height = Me.Height
    End Sub
#End Region

#Region "メソッド"
    ''' <summary>
    ''' テーブル表示
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Private Function MIntDisplayTable() As Integer
        Dim intReturn As Integer
        Dim dicTableInfoList As Dictionary(Of String, String)

        'テーブル取得
        dicTableInfoList = New Dictionary(Of String, String)
        intReturn = CllControl.MINtGetTableList(dicTableInfoList)
        If intReturn = csINTFunction_Error Then
            MessageBox.Show("テーブル取得に失敗しました。", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            '異常終了
            Return csINTFunction_Error
        End If

        'テーブル情報セット
        With CllDataControl
            .PDIcBeforeTableList = CllControl.PDIcBeforeTableList
            .PDIcAfterTableList = CllControl.PDIcAfterTableList
        End With

        'テーブル表示
        With dgvTable
            'クリア
            .Rows.Clear()

            For Each strTableName As String In dicTableInfoList.Keys
                '主キー確認
                Dim blnPrimaryKey As Boolean
                '##S EMC-1012-018 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                '##                intReturn = MIntGetTargetTablePrimaryKey(strTableName, blnPrimaryKey)
                Dim blnCustomKey As Boolean
                intReturn = MIntGetTargetTablePrimaryKey(strTableName, blnPrimaryKey, , blnCustomKey)
                '##E EMC-1012-018 
                '行追加
                Dim cllRow As DataGridViewRow = New DataGridViewRow
                With cllRow
                    .CreateCells(dgvTable)

                    'テーブル名
                    With .Cells(clmTableName.Index)
                        .Value = strTableName
                        '.ReadOnly = True
                    End With

                    '##S EMC-1012-019 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                    Dim intCount As Integer = 0
                    Dim strComparisonKeyType(intCount) As String
                    Dim cmbDataGridViewComboBoxCell As DataGridViewComboBoxCell = CType(.Cells(clmPrimaryKey.Index), DataGridViewComboBoxCell)
                    With .Cells(clmPrimaryKey.Index)
                        '比較キー
                        If blnCustomKey = True Then cmbDataGridViewComboBoxCell.Items.Add(csSTrComparisonTarget_CustomKey)
                        '主キー
                        If blnPrimaryKey = True Then cmbDataGridViewComboBoxCell.Items.Add(csSTrComparisonTarget_PrimaryKey)
                        'キー無し
                        cmbDataGridViewComboBoxCell.Items.Add(csSTrComparisonTarget_NoSetting)
                        '追加
                        .Value = cmbDataGridViewComboBoxCell.Items(0)
                    End With
                    '##E EMC-1012-019
                End With

                '追加
                intReturn = .Rows.Add(cllRow)

            Next strTableName
        End With

        'テーブルリスト確認処理
        intReturn = MIntCheckTableList(dicTableInfoList)

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' テーブルリスト確認処理
    ''' </summary>
    ''' <param name="pmvdicTableInfoList">テーブル情報リスト</param>
    ''' <returns>正常終了=csINTFunction_Ok</returns>
    ''' <remarks></remarks>
    Private Function MIntCheckTableList(ByVal pmvdicTableInfoList As Dictionary(Of String, String)) As Integer

        Dim intReturn As Integer
        Dim strTableName As String
        Dim blnPrimaryKey As Boolean
        Dim dicPrimaryKey As New Dictionary(Of String, classlPrimaryKeyInfo)

        'レコード処理に必要な情報を取得する
        'テーブル名取得
        strTableName = pmvdicTableInfoList.Keys(0)
        '主キー確認
        intReturn = MIntGetTargetTablePrimaryKey(strTableName, blnPrimaryKey, dicPrimaryKey)

        With CllDataControl
            '主キー設定
            .PDIcPrimaryKeyInfo = dicPrimaryKey
            'テーブル名設定
            .PSTrTableName = strTableName
            '差分列リスト
            .PLStDifferenceColumn = New List(Of String)
        End With

        'バックグラウンド実行処理
        Call MSubBackground(pmvdicTableInfoList)
        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' レコード表示
    ''' </summary>
    ''' <param name="pmvstrTableName">テーブル名</param>
    ''' <returns>正常終了=csINTFunction_Ok</returns>
    ''' <remarks></remarks>
    Private Function MIntDisplayRecord(ByVal pmvstrTableName As String) As Integer
        Dim intReturn As Integer
        Dim blnPrimaryKey As Boolean
        Dim dicPrimaryKey As New Dictionary(Of String, classlPrimaryKeyInfo)

        '##S EMC-1012-020 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
        '##        If dgvTable.Rows.Count = 1 Then
        '##            Return csINTFunction_Ok
        '##        End If
        '##E EMC-1012-020

        '主キー確認
        intReturn = MIntGetTargetTablePrimaryKey(pmvstrTableName, blnPrimaryKey, dicPrimaryKey)

        '##S EMC-1012-021 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
        Call MSubKeySelectionMode(False)
        Dim strMessageBox As String = "{0} には主キーが設定されていません。比較キーを指定しますか？" & Environment.NewLine &
                                      "　[  はい  ]　比較キー選択画面を開きます。" & Environment.NewLine &
                                      "　[ いいえ ]　全フィールドを比較キーとして比較します。"
        '主キー情報確認
        If CllControl.PBLnMaintenanceMode = True OrElse dicPrimaryKey Is Nothing OrElse dicPrimaryKey.Count = 0 Then
            If CllControl.PBLnMaintenanceMode = True OrElse
                MsgBox(String.Format(strMessageBox, pmvstrTableName), MsgBoxStyle.Exclamation Or MsgBoxStyle.YesNo, "MdbComparisonTool") = MsgBoxResult.Yes Then
                'キー選択画面を表示する
                Call MSubKeySelectionMode(True)
                Return csINTFunction_Cancel
            Else

                'なんか書きます　畔柳

                'キー選択がない場合は、主キーディクショナリに全フィールドを格納する
                dicPrimaryKey = CllControl.PDIcBeforeTableList.Item(pmvstrTableName).PDIcPrimaryKeyInfo
            End If
        End If

        If dgvTable.Rows.Count = 1 Then
            Return csINTFunction_Ok
        End If
        '##E EMC-1012-021

        With CllDataControl
            '主キー設定
            .PDIcPrimaryKeyInfo = dicPrimaryKey
            'テーブル名設定
            .PSTrTableName = pmvstrTableName
            '差分列リスト
            .PLStDifferenceColumn = New List(Of String)
        End With

        'バックグラウンド実行処理
        Call MSubBackground(pmvstrTableName)
        '正常終了
        Return csINTFunction_Ok
    End Function

    '##S EMC-1012-022 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    ''' <summary>
    ''' 対象テーブル主キー有無取得
    ''' </summary>
    ''' <param name="pmvstrTargetTableName">対象テーブル名</param>
    ''' <param name="pmrblnTargetPrimaryKey">対象主キー</param>
    ''' <param name="pmordicTargetPrimaryKey">対象主キーディクショナリ</param>
    ''' <param name="pmorblnTargetCustomKey">対象比較キー</param>
    ''' <returns>正常終了=csINTFunction_Ok</returns>
    ''' <remarks></remarks>
    Private Function MIntGetTargetTablePrimaryKey(
                        ByVal pmvstrTargetTableName As String,
                        ByRef pmrblnTargetPrimaryKey As Boolean,
                        Optional ByRef pmordicTargetPrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo) = Nothing,
                        Optional ByRef pmorblnTargetCustomKey As Boolean = False
                            ) As Integer
        '##E EMC-1012-022
        Dim strTableName As String = pmvstrTargetTableName
        Dim cllTargetTable As classlTableInfo

        'テーブル名の存在を確認
        With CllControl
            If .PDIcBeforeTableList.ContainsKey(strTableName) = True Then
                '前テーブルに存在する場合
                cllTargetTable = .PDIcBeforeTableList(strTableName)
            Else
                '上記以外
                cllTargetTable = .PDIcAfterTableList(strTableName)
            End If
        End With

        With cllTargetTable
            '主キー有無を引数に設定
            pmrblnTargetPrimaryKey = .PBLnPrimaryKey
            '##S EMC-1012-023 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
            pmorblnTargetCustomKey = .PBLnCustomKey
            '##E EMC-1012-023

            '主キー確認
            If Not (pmordicTargetPrimaryKey Is Nothing) Then
                '空でない場合

                '##S EMC-1012-024 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                For Int As Integer = 0 To dgvTable.Rows.Count - 1
                    If strTableName.Equals(dgvTable.Rows(Int).Cells(clmTableName.Index).Value.ToString) Then
                        Select Case dgvTable.Rows(Int).Cells(clmPrimaryKey.Index).Value.ToString
                            Case csSTrComparisonTarget_CustomKey
                                'カスタムキーは後回し　畔柳
                                'pmordicTargetPrimaryKey = .PDIcCustomKey
                            Case csSTrComparisonTarget_PrimaryKey
                                pmordicTargetPrimaryKey = .PDIcPrimaryKeyInfo
                            Case Else
                                pmordicTargetPrimaryKey = Nothing
                        End Select
                        Exit For
                    End If
                Next
                '##E EMC-1012-024
            End If

        End With

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' データソース取得処理
    ''' </summary>
    ''' <param name="pmvadorecBefore">テーブル(前)レコードセット</param>
    ''' <param name="pmvadorecAfter">テーブル(後)レコードセット</param>
    ''' <param name="pmrdttBefore">データテーブル(前)</param>
    ''' <param name="pmrdttAfter">データテーブル(後)</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error、差分なし=csINTFunction_NoRecord、処理中断=csINTFunction_Cancel</returns>
    ''' <remarks></remarks>
    Private Function MIntGetDataSource(
                        ByVal pmvstrTableName As String,
                        ByVal pmvdrBefore As IDataReader,
                        ByVal pmvdrAfter As IDataReader,
                        ByRef pmrdttBefore As DataTable,
                        ByRef pmrdttAfter As DataTable
                        ) As Integer

        Dim intReturnBefore As Integer
        Dim intReturnAfter As Integer
        Dim dicPrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo)
        Dim dttBefore As DataTable
        Dim dttAfter As DataTable

        '主キー情報を取得
        dicPrimaryKey = CllDataControl.PDIcPrimaryKeyInfo


        'データテーブルを取得
        dttBefore = CllControl.PDIcBeforeTableList(pmvstrTableName).PDttTable
        If Not dttBefore.Columns.Contains(csSTRFieldName_DifferenceStatus) Then       '既にDifferenceStatus列がある（DataTableが作成されている）場合は新たに作成しない
            dttBefore = MDttMakeNewDataTable(pmvdrBefore, dttBefore)
        End If

        dttAfter = CllControl.PDIcAfterTableList(pmvstrTableName).PDttTable
        If Not dttAfter.Columns.Contains(csSTRFieldName_DifferenceStatus) Then       '既にDifferenceStatus列がある（DataTableが作成されている）場合は新たに作成しない
            dttAfter = MDttMakeNewDataTable(pmvdrAfter, dttAfter)
        End If

        '主キー情報確認
        If dicPrimaryKey Is Nothing Then
            '存在しない場合

            'データテーブルを引数へ返却
            pmrdttBefore = dttBefore
            pmrdttAfter = dttAfter

            '差分なし
            Return csINTFunction_NoRecord
        Else
            '上記以外

            'データ差分確認処理
            'テーブル(前)
            intReturnBefore = MIntDiffDataTable(dicPrimaryKey, dttBefore, dttAfter)
            '中断確認
            If intReturnBefore = csINTFunction_Cancel Then
                '処理中断
                Return csINTFunction_Cancel
            End If
            'テーブル(後)
            intReturnAfter = MIntDiffDataTable(dicPrimaryKey, dttAfter, dttBefore)
            '中断確認
            If intReturnAfter = csINTFunction_Cancel Then
                '処理中断
                Return csINTFunction_Cancel
            End If

            '結果確認1
            If intReturnBefore = csINTFunction_Error _
            OrElse intReturnAfter = csINTFunction_Error Then
                'どちらかがエラーの場合
                Return csINTFunction_Error
            End If

            'データテーブルを引数へ返却
            pmrdttBefore = dttBefore
            pmrdttAfter = dttAfter

            '結果確認2
            If intReturnBefore = csINTFunction_Ok OrElse intReturnAfter = csINTFunction_Ok Then
                '差分ありの場合
                BlnMaster_DiffRecordFlg = True
                '正常終了
                Return csINTFunction_Ok
            Else
                '上記以外
                '差分なし
                Return csINTFunction_NoRecord
            End If
        End If

    End Function

    ''' <summary>
    ''' データソース設定処理
    ''' </summary>
    ''' <param name="pmvdgvTarget">対象データグリッドビュー</param>
    ''' <param name="pmvdttTarget">対象データテーブル</param>
    ''' <returns>正常終了=csINTFunction_Ok</returns>
    ''' <remarks></remarks>
    Private Function MIntSetDataSource(
                        ByVal pmvdgvTarget As DataGridView,
                        ByVal pmvdttTarget As DataTable
                            ) As Integer

        Dim colTarget As DataGridViewColumn
        Dim colsmSetting As DataGridViewColumnSortMode = DataGridViewColumnSortMode.Programmatic
        Dim strColName As String

        '対象データ
        With pmvdgvTarget
            '空にする
            Call .Columns.Clear()
            'データソースに設定
            .DataSource = pmvdttTarget
        End With

        '列の設定
        For Each colTarget In pmvdgvTarget.Columns
            With colTarget
                'ユーザのソートを無効に設定
                .SortMode = colsmSetting
                '列名を取得する
                strColName = CStr(.HeaderCell.Value)

                '主キーが存在する場合
                If Not (CllDataControl.PDIcPrimaryKeyInfo Is Nothing) Then
                    '列名が主キーに含まれる場合
                    If CllDataControl.PDIcPrimaryKeyInfo.ContainsKey(strColName) = True Then
                        'ヘッダ色変更処理
                        Call MSubSetHeaderColor(pmvdgvTarget, colTarget, CLlHeaderColor_PrimaryKey)
                    End If
                End If

                '差分列リストが存在する場合
                If Not (CllDataControl.PLStDifferenceColumn Is Nothing) Then
                    '列名が差分列リストに含まれる場合
                    If CllDataControl.PLStDifferenceColumn.Contains(strColName) = True Then
                        'ヘッダ色変更処理
                        Call MSubSetHeaderColor(pmvdgvTarget, colTarget, CLlHeaderColor_DifferenceColumn)
                    End If
                End If

                '差分判定列の場合
                If .Name = csSTRFieldName_DifferenceStatus Then
                    '非表示
                    .Visible = False
                End If
            End With
        Next

        'プログレスバーを1つ進める
        prbBackground.Value += 1

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' ヘッダ色変更処理
    ''' </summary>
    ''' <param name="pmvdgvTarget">対象データグリッドビュー</param>
    ''' <param name="pmvcolTarget">対象データグリッドビュー列</param>
    ''' <param name="pmvcllColor">色</param>
    ''' <remarks></remarks>
    Private Sub MSubSetHeaderColor(
                        ByVal pmvdgvTarget As DataGridView,
                        ByVal pmvcolTarget As DataGridViewColumn,
                        ByVal pmvcllColor As Color
                            )

        'Visualスタイルを無効にする
        pmvdgvTarget.EnableHeadersVisualStyles = False
        'ヘッダ色を変更する
        pmvcolTarget.HeaderCell.Style.BackColor = pmvcllColor
    End Sub

    ''' <summary>
    ''' 新規データテーブル作成
    ''' </summary>
    ''' <param name="pmvadorecRecord">レコードセット</param>
    ''' <returns>正常終了=DataTable、レコードなし=New DataTable</returns>
    ''' <remarks></remarks>
    Private Function MDttMakeNewDataTable(ByVal pmvdrRecord As IDataReader, ByVal pmvdttTable As DataTable) As DataTable

        Dim dttRecord As DataTable
        Dim colRecord As DataColumn
        Dim intIndex As Integer
        Dim intMaxIndex As Integer
        Dim dicFieldName As New Dictionary(Of String, String)
        Dim kvpFieldName As KeyValuePair(Of String, String)
        Dim strFieldName As String
        Dim strTempFieldName As String
        Dim strValue As String

        Const strTempWord As String = "Temp"

        Try
            'レコードセット確認
            If pmvdrRecord Is Nothing Then
                'レコードなし
                Return New DataTable
            End If

            'While pmvdrRecord.Read()
            '    Dim strline As String = ""
            '    For i As Integer = 0 To 5
            '        strline = strline & pmvdrRecord.GetValue(i)
            '        strline = strline & vbTab
            '    Next
            '    Debug.WriteLine(strline)
            'End While

            While pmvdrRecord.Read()
                Dim row As DataRow = pmvdttTable.NewRow()

                For i As Integer = 0 To pmvdrRecord.FieldCount - 1
                    row(i) = pmvdrRecord.GetValue(i)
                Next

                pmvdttTable.Rows.Add(row)
            End While


            'pmvdttTable.Load(pmvdrRecord)

            'ワークデータテーブルの型をデータテーブルへ複製
            dttRecord = pmvdttTable.Clone

            'データテーブルを1列ずつ読み込み
            For Each colRecord In dttRecord.Columns
                With colRecord
                    'Boolean型の確認
                    If .DataType = Type.GetType("System.Boolean") Then
                        'String型へ変更
                        .DataType = Type.GetType("System.String")

                        'フィールド名を一時的に変更する
                        strFieldName = .ColumnName
                        strTempFieldName = strTempWord & strFieldName
                        .ColumnName = strTempFieldName
                        'フィールド名を追加
                        Call dicFieldName.Add(strFieldName, strTempFieldName)
                    End If
                End With
            Next
            '差分判定列を追加
            colRecord = New DataColumn(csSTRFieldName_DifferenceStatus, Type.GetType("System.String"))
            Call dttRecord.Columns.Add(colRecord)

            'データをマージ
            'フィールド名が一致している列のみデータを流し込む
            dttRecord.Merge(pmvdttTable, True, MissingSchemaAction.Ignore)

            If dicFieldName.Count > 0 Then

                'フィールド名を1つずつ読み込み
                For Each kvpFieldName In dicFieldName
                    With kvpFieldName
                        'フィールド名を元に戻す
                        dttRecord.Columns(.Value).ColumnName = .Key
                    End With
                Next

                intMaxIndex = pmvdttTable.Rows.Count - 1
                '行データ
                For intIndex = 0 To intMaxIndex
                    'フィールド名を1つずつ読み込み
                    For Each kvpFieldName In dicFieldName
                        With kvpFieldName
                            strValue = pmvdttTable.Rows(intIndex)(.Key).ToString
                            dttRecord.Rows(intIndex)(.Key) = strValue
                        End With
                    Next
                Next intIndex
            End If
        Catch ex As ConstraintException

            Dim rowErrors = pmvdttTable.GetErrors()
            System.Diagnostics.Debug.WriteLine("YourDataTable Errors:" & rowErrors.Length)
            For i = 0 To rowErrors.Length - 1
                For Each col As DataColumn In rowErrors(i).GetColumnsInError()
                    System.Diagnostics.Debug.WriteLine(col.ColumnName & ":" & rowErrors(i).GetColumnError(col))
                Next
            Next

            '異常終了
            dttRecord = Nothing

        End Try

        '正常終了
        Return dttRecord

    End Function

    ''' <summary>
    ''' プログレスバー初期化処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubInitProgressBar()

        '設定値
        '  0～100：バックグラウンド主処理
        '101～102：バックグラウンド後処理
        With prbBackground
            .Minimum = 0
            .Maximum = 10000
            .Value = 0
        End With

        '変数初期化
        LngMaster_CheckedRecordCount = 0&
        LngMaster_TotalRecordCount = 0&
        BlnMaster_DiffRecordFlg = False

    End Sub

    ''' <summary>
    ''' 確認済みレコード数更新付きプログレスバー設定処理
    ''' </summary>
    ''' <param name="pmvintAddCount">追加カウント</param>
    ''' <remarks>
    ''' プログレスバーの変更と、確認済みレコード数の更新をしたい場合に使用する。
    ''' 処理中にプログレスバーの変更をしたい場合は
    ''' 「MSubSetProgressBar」を使用すること。
    ''' </remarks>
    Private Sub MSubSetProgressBar_CheckedRecordCount(ByVal pmvintAddCount As Integer)

        'プログレスバーを更新
        Call MSubSetProgressBar(pmvintAddCount)
        '確認済みレコード数を更新
        LngMaster_CheckedRecordCount += CLng(pmvintAddCount)

    End Sub

    ''' <summary>
    ''' プログレスバー設定処理
    ''' </summary>
    ''' <param name="pmvintAddCount">追加カウント</param>
    ''' <remarks>
    ''' プログレスバーの変更をしたい場合に使用する。
    ''' 処理後にプログレスバーの変更と、確認済みレコード数の更新をしたい場合は
    ''' 「MSubSetProgressBar_CheckedRecordCount」を使用すること。
    ''' </remarks>
    Private Sub MSubSetProgressBar(ByVal pmvintAddCount As Integer)

        Dim lngCount As Long
        Dim lngMaxCount As Long
        Dim intCounter As Integer
        Dim intValue As Integer

        '値取得
        lngCount = LngMaster_CheckedRecordCount + CLng(pmvintAddCount)
        lngMaxCount = LngMaster_TotalRecordCount

        '最大値確認
        If lngMaxCount > 0& Then
            '割合へ変換
            intCounter = CInt((lngCount * 100&) / lngMaxCount)
            '現在の値を取得
            intValue = prbBackground.Value
            '値確認
            If intCounter > intValue Then
                '進行状況表示処理の呼び出し
                Call bgwBackground.ReportProgress(intCounter)
            End If

        End If

    End Sub

    ''' <summary>
    ''' 描画停止処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetDataGridViewSuspend()

        Call dgvTable.SuspendLayout()
        Call dgvRecord1.SuspendLayout()
        Call dgvRecord2.SuspendLayout()

    End Sub

    ''' <summary>
    ''' 描画開始処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetDataGridViewResume()

        Call dgvTable.ResumeLayout()
        Call dgvRecord1.ResumeLayout()
        Call dgvRecord2.ResumeLayout()

    End Sub

    ''' <summary>
    ''' バックグラウンド開始時フォーム設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetFrmStartBackground()

        Dim blnEnabledFlg As Boolean

        '描画停止処理
        Call MSubSetDataGridViewSuspend()

        '全フォーム：非活性
        blnEnabledFlg = False
        Call MSubSetControlsSetting(Controls, blnEnabledFlg)

        '中断ボタン
        With cmdBackCancel
            .Enabled = True
        End With

        'マウスカーソル：待機
        Me.Cursor = Cursors.WaitCursor

    End Sub

    ''' <summary>
    ''' バックグラウンド終了時フォーム設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetFrmEndBackground()

        Dim blnEnabledFlg As Boolean

        '描画開始処理
        Call MSubSetDataGridViewResume()

        '全フォーム：活性
        blnEnabledFlg = True
        Call MSubSetControlsSetting(Controls, blnEnabledFlg)

        'マウスカーソル：デフォルト
        Me.Cursor = Cursors.Default

    End Sub

    ''' <summary>
    ''' コントロール有効設定処理
    ''' </summary>
    ''' <param name="pmvcntcllControls">コントロール</param>
    ''' <param name="pmvblnSetting">有効・無効設定</param>
    ''' <remarks>Enabled、Visible等の個別設定は全て「MSubSetControlsSetting」で制御する</remarks>
    Private Sub MSubSetControlsSetting(
                        ByVal pmvcntcllControls As Control.ControlCollection,
                        ByVal pmvblnSetting As Boolean
                            )

        Dim cntValue As Control
        Dim blnEnabledFlg As Boolean

        'コントロールを1つずつ読み込む
        For Each cntValue In pmvcntcllControls
            With cntValue
                '設定値取得
                If pmvblnSetting = True Then
                    '活性化の場合

                    Select Case .Name
                        Case chkTableDiffer.Name
                            'テーブル相違のみチェックボックス
                            ''差分テーブルフラグON ：  活性
                            ''差分テーブルフラグOFF：非活性
                            blnEnabledFlg = BlnMaster_DiffTableFlg

                        Case cmdDiffResult.Name, chkRecordDiffer.Name
                            '結果出力ボタン
                            'レコード相違のみチェックボックス
                            ''差分レコードフラグON ：  活性
                            ''差分レコードフラグOFF：非活性
                            blnEnabledFlg = BlnMaster_DiffRecordFlg

                        Case lblDifferMessage.Name
                            '差分メッセージラベル
                            ''差分レコードフラグON ：  活性、  表示
                            ''差分レコードフラグOFF：非活性、非表示
                            blnEnabledFlg = BlnMaster_DiffRecordFlg
                            lblDifferMessage.Visible = BlnMaster_DiffRecordFlg

                        Case cmdSelTo1.Name, cmdSelTo2.Name
                            'セル選択1、セル選択2ボタン
                            If CllDataControl.PDIcPrimaryKeyInfo Is Nothing _
                            OrElse BlnMaster_TableCheckedFlg = False _
                            OrElse (dgvRecord1.ColumnCount = 0 AndAlso dgvRecord2.ColumnCount = 0) Then
                                '主キーが存在しない、
                                'または、テーブル確認済みフラグOFF、
                                'または、データグリッドビューが空の場合
                                blnEnabledFlg = False
                            End If

                        Case lblBreakMessage.Name
                            '中断メッセージ表示ラベル
                            ''テーブル確認済みフラグON ：非活性、非表示
                            ''テーブル確認済みフラグOFF：  活性、  表示
                            blnEnabledFlg = Not (BlnMaster_TableCheckedFlg)
                            lblBreakMessage.Visible = Not (BlnMaster_TableCheckedFlg)

                        Case cmdCertificate.Name
                            '証明出力ボタン
                            ''テーブル確認済みフラグON ：  活性
                            ''テーブル確認済みフラグOFF：非活性
                            blnEnabledFlg = BlnMaster_TableCheckedFlg

                        Case prbBackground.Name
                            'プログレスバー
                            blnEnabledFlg = False
                            prbBackground.Value = 0

                        Case cmdBackCancel.Name
                            '中断ボタン
                            blnEnabledFlg = False

                        Case Else
                            '上記以外
                            blnEnabledFlg = True

                    End Select
                Else
                    '非活性化の場合
                    Select Case .Name
                        Case prbBackground.Name
                            'プログレスバー
                            blnEnabledFlg = True
                            prbBackground.Value = 1

                        Case Else
                            '上記以外
                            blnEnabledFlg = False
                    End Select
                End If

                '設定値反映
                .Enabled = blnEnabledFlg

                '子コントロール設定
                Call MSubSetControlsSetting(cntValue.Controls, pmvblnSetting)
            End With
        Next

    End Sub

    ''' <summary>
    ''' データ差分確認処理
    ''' </summary>
    ''' <param name="pmcdicPrimaryKey">主キーディクショナリ</param>
    ''' <param name="pmvdttTarget">対象データテーブル</param>
    ''' <param name="pmvdttBase">比較元データテーブル</param>
    ''' <param name="pmovblnTableCompareFlg">テーブル比較フラグ</param>
    ''' <returns>差分あり=csINTFunction_Ok、差分なし=csINTFunction_NoRecord、処理中断=csINTFunction_Cancel</returns>
    ''' <remarks>
    ''' テーブル比較フラグONで差分ありと判定した場合、
    ''' 差分列リストにはデータを格納せず、「差分あり=csINTFunction_Ok」を返却して処理終了する。</remarks>
    Private Function MIntDiffDataTable(
                        ByVal pmcdicPrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo),
                        ByVal pmvdttTarget As DataTable,
                        ByVal pmvdttBase As DataTable,
                        Optional ByVal pmovblnTableCompareFlg As Boolean = False
                            ) As Integer

        Dim intCounter As Integer = 0
        Dim intRecordCount As Integer = pmvdttTarget.Rows.Count
        Dim rowBase As DataRow()
        Dim rowTarget As DataRow
        Dim colTarget As DataColumn
        Dim strFilter As String
        Dim blnDiffFlg As Boolean
        Dim blnDiffResultFlg As Boolean = False

        Dim lstDifferenceColumn As List(Of String)

        Dim strTarget As String
        Dim strBase As String
        Dim strStatus As String

        '##S EMC-1012-025 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
        If CllControl.PBLnMaintenanceMode = True Then
            '処理中断
            Return csINTFunction_NoRecord
        End If
        '##E EMC-1012-025

        '主キー確認
        If pmcdicPrimaryKey Is Nothing Then
            '差分なし
            Return csINTFunction_NoRecord
        End If

        '対象列を1列ずつ読み込む
        For Each colTarget In pmvdttTarget.Columns
            With colTarget
                'ベース列に存在しない場合
                If pmvdttBase.Columns.Contains(.ColumnName) = False Then
                    'テーブル比較フラグONの場合
                    If pmovblnTableCompareFlg = True Then
                        'プログレスバー更新処理
                        Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
                        '正常終了：差分あり
                        Return csINTFunction_Ok
                    Else
                        '上記以外
                        '差分列リストに追加する
                        Call CllDataControl.PLStDifferenceColumn.Add(.ColumnName)
                    End If
                End If
            End With
        Next

        '差分列リストを取得
        lstDifferenceColumn = CllDataControl.PLStDifferenceColumn

        '対象行を1行ずつ読み込む
        For Each rowTarget In pmvdttTarget.Rows

            'キャンセル確認
            If bgwBackground.CancellationPending = True Then
                'キャンセルの場合

                '処理中断
                Return csINTFunction_Cancel
            End If

            'カウンタを進める
            intCounter += 1
            'プログレスバーを更新
            Call MSubSetProgressBar(intCounter)

            'ベースデータが空
            If pmvdttBase.Rows.Count = 0 Then
                'テーブル比較フラグONの場合
                If pmovblnTableCompareFlg = True Then
                    'プログレスバー更新処理
                    Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
                    '正常終了：差分あり
                    Return csINTFunction_Ok
                End If

                'ステータスを設定
                strStatus = New String(CChar(csSTRDifferenceStatus_Nothing), pmvdttTarget.Columns.Count - 2)
                '差分判定列に格納
                rowTarget(csSTRFieldName_DifferenceStatus) = strStatus
                '差分結果フラグON
                blnDiffResultFlg = True
                '次のループ
                Continue For
            End If

            strFilter = vbNullString
            For Each cllPrimaryKeyInfo As classlPrimaryKeyInfo In pmcdicPrimaryKey.Values
                With cllPrimaryKeyInfo
                    'ベース列のキー確認
                    If pmvdttBase.Columns.Contains(.PSTrCOLUMN_NAME) = True Then
                        '存在する場合

                        'フィルタが空でない場合
                        If strFilter <> vbNullString Then
                            strFilter &= " And "
                        End If
                        'フィルタに追加
                        strFilter &= .PSTrCOLUMN_NAME & " = '" & rowTarget(.PSTrCOLUMN_NAME).ToString & "'"
                    End If
                End With
            Next

            'ベース行を用意
            rowBase = pmvdttBase.Select(strFilter)
            'ベース行が空
            If rowBase.Length = 0 Then
                'テーブル比較フラグONの場合
                If pmovblnTableCompareFlg = True Then
                    'プログレスバー更新処理
                    Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
                    '正常終了：差分あり
                    Return csINTFunction_Ok
                End If

                'ステータスを設定
                strStatus = New String(CChar(csSTRDifferenceStatus_Nothing), pmvdttTarget.Columns.Count - 2)
                '差分判定列に格納
                rowTarget(csSTRFieldName_DifferenceStatus) = strStatus
                '差分結果フラグON
                blnDiffResultFlg = True
                '次のループ
                Continue For
            End If

            '差分フラグOFF
            blnDiffFlg = False
            'ステータスを空
            strStatus = vbNullString

            '1列ずつ読み込む
            For Each colTarget In pmvdttTarget.Columns
                With colTarget
                    '差分判定列の場合はループ終了
                    If .ColumnName = csSTRFieldName_DifferenceStatus Then
                        Exit For
                    End If

                    '差分列リスト確認
                    If lstDifferenceColumn.Contains(.ColumnName) = True Then
                        '存在する場合

                        'ステータスに追加
                        strStatus &= csSTRDifferenceStatus_Difference
                        '差分フラグON
                        blnDiffFlg = True
                    Else
                        '上記以外

                        strTarget = rowTarget(.ColumnName).ToString
                        strBase = rowBase(0)(.ColumnName).ToString
                        '差分確認
                        If strTarget <> strBase Then
                            'テーブル比較フラグONの場合
                            If pmovblnTableCompareFlg = True Then
                                'プログレスバー更新処理
                                Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
                                '正常終了：差分あり
                                Return csINTFunction_Ok
                            End If

                            'ステータスに追加
                            strStatus &= csSTRDifferenceStatus_Difference
                            '差分フラグON
                            blnDiffFlg = True
                        Else
                            'ステータスに追加
                            strStatus &= csSTRDifferenceStatus_Match
                        End If
                    End If
                End With
            Next

            '差分フラグ確認
            If blnDiffFlg = True Then
                '差分判定列に格納
                rowTarget(csSTRFieldName_DifferenceStatus) = strStatus
                '差分結果フラグON
                blnDiffResultFlg = True
            End If

        Next

        'プログレスバー更新処理
        Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)

        '差分結果フラグ確認
        If blnDiffResultFlg = True Then
            '正常終了：差分あり
            Return csINTFunction_Ok
        Else
            'レコードなし：差分なし
            Return csINTFunction_NoRecord
        End If

    End Function

    ''' <summary>
    ''' 背景色変更処理
    ''' </summary>
    ''' <param name="pmvrowTarget">対象データグリッドビュー行</param>
    ''' <param name="pmvobjCollor">色</param>
    ''' <remarks></remarks>
    Private Sub MSubChangeRowBackColor(
                        ByVal pmvrowTarget As DataGridViewRow,
                        ByVal pmvobjCollor As Color)

        '背景色を変更
        pmvrowTarget.DefaultCellStyle.BackColor = pmvobjCollor
        '差分判定列を更新する
        pmvrowTarget.Cells(csSTRFieldName_DifferenceStatus).Value = True

    End Sub

    ''' <summary>
    ''' テーブルリスト差分確認処理
    ''' </summary>
    ''' <param name="pmvdicPrimaryKey">主キーディクショナリ</param>
    ''' <param name="pmvadodbTargetRecord">対象レコードセット</param>
    ''' <param name="pmvadodbBaseRecord">比較元レコードセット</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error、差分なし=csINTFunction_NoRecord、主キーなし=csINTFunction_End</returns>
    ''' <remarks></remarks>
    Private Function MIntDiffTableList(
                        ByVal pmvstrTableName As String,
                        ByVal pmvdicPrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo),
                        ByVal pmvdrTargetRecord As IDataReader,
                        ByVal pmvdtBaseRecord As IDataReader,
                        ByVal pmvlngTargetRecordCount As Long,
                        ByVal pmvlngBaseRecordCount As Long
                            ) As Integer

        Dim blnResult As Boolean
        Dim intReturn As Integer
        Dim intRecordCount As Integer
        Dim intTargetColumnCount As Integer
        Dim intBaseColumnCount As Integer

        Dim dttTarget As DataTable
        Dim dttBase As DataTable

        '##S EMC-1012-026 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
        'メンテナンスモードの場合は差分比較を行わない
        If CllControl.PBLnMaintenanceMode = True Then
            'プログレスバー更新処理
            intRecordCount = 0
            Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
            '処理終了
            Return csINTFunction_End
        End If
        '##E EMC-1012-026

        '主キー確認
        If pmvdicPrimaryKey Is Nothing OrElse pmvdicPrimaryKey.Count = 0 Then
            '存在しない場合：比較処理の対象外とする
            'プログレスバー更新処理
            intRecordCount = pmvlngTargetRecordCount + pmvlngBaseRecordCount
            Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
            '処理終了
            Return csINTFunction_End
        End If

        'レコード数確認
        If pmvlngTargetRecordCount <> pmvlngBaseRecordCount Then
            '異なる場合：差分ありと判断する
            'プログレスバー更新処理
            intRecordCount = pmvlngTargetRecordCount + pmvlngBaseRecordCount
            Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
            '正常終了
            Return csINTFunction_Ok
        ElseIf pmvlngTargetRecordCount = 0 AndAlso pmvlngBaseRecordCount = 0 Then
            'どちらも空の場合：比較処理の対象外とする
            '処理終了
            Return csINTFunction_End
        End If

        'データテーブルを取得
        dttTarget = MDttMakeNewDataTable(pmvdrTargetRecord, CllControl.PDIcBeforeTableList(pmvstrTableName).PDttTable)
        dttBase = MDttMakeNewDataTable(pmvdtBaseRecord, CllControl.PDIcBeforeTableList(pmvstrTableName).PDttTable)

        '列数を取得
        intTargetColumnCount = dttTarget.Columns.Count
        intBaseColumnCount = dttBase.Columns.Count
        '列数確認
        If intTargetColumnCount <> intBaseColumnCount Then
            '異なる場合：差分ありと判断する
            'プログレスバー更新処理
            intRecordCount = pmvlngTargetRecordCount + pmvlngBaseRecordCount
            Call MSubSetProgressBar_CheckedRecordCount(intRecordCount)
            '正常終了
            Return csINTFunction_Ok
        End If

        'データ差分確認処理1
        'データテーブルを行で比較
        blnResult = dttTarget.AsEnumerable().SequenceEqual(dttBase.AsEnumerable(), DataRowComparer.Default)
        '結果確認
        If blnResult = True Then
            '行比較で一致している場合

            '差分なし
            Return csINTFunction_NoRecord
        Else
            '上記以外
            '行比較で不一致でも、セル比較で一致するケースが存在するため詳細比較を通す

            'データ差分確認処理2-1
            '対象→ベース、テーブル比較フラグON
            intReturn = MIntDiffDataTable(pmvdicPrimaryKey, dttTarget, dttBase, True)
            '結果確認
            If intReturn = csINTFunction_Ok Then
                '差分ありの場合
                'プログレスバー更新処理：ベースも完了したとみなす
                Call MSubSetProgressBar_CheckedRecordCount(pmvlngBaseRecordCount)
                '正常終了
                Return csINTFunction_Ok
            End If

            'データ差分確認処理2-2
            'ベース→対象、テーブル比較フラグON
            intReturn = MIntDiffDataTable(pmvdicPrimaryKey, dttBase, dttTarget, True)
            '結果確認
            If intReturn = csINTFunction_Ok Then
                '差分ありの場合
                '正常終了
                Return csINTFunction_Ok
            End If

            '差分なし
            Return csINTFunction_NoRecord
        End If
    End Function

    ''' <summary>
    ''' テーブルリスト変更処理
    ''' </summary>
    ''' <param name="pmvdicResultTableName">結果テーブル名ディクショナリ</param>
    ''' <returns>正常終了=csINTFunction_Ok、レコードなし=csINTFunction_NoRecord</returns>
    ''' <remarks></remarks>
    Private Function MIntChangeTableList(ByVal pmvdicResultTableName As Dictionary(Of String, String)) As Integer

        Dim rowTable As DataGridViewRow
        Dim strTableName As String

        '##S EMC-1012-027 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
        '##        '結果テーブル名確認
        '##        If pmvdicResultTableName.Count = 0 Then
        '##            'レコードなし
        '##            Return csINTFunction_NoRecord
        '##        End If
        '##E EMC-1012-027

        'テーブルリストを1つずつ読み込む
        For Each rowTable In dgvTable.Rows
            With rowTable

                '##S EMC-1012-028 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                .DefaultCellStyle.ForeColor = CLlForeColor_Default
                '##E EMC-1012-028

                strTableName = .Cells(0).Value.ToString
                'テーブル名確認
                If pmvdicResultTableName.ContainsKey(strTableName) = True Then
                    'テーブル名が結果テーブル名に含まれる場合
                    '背景色を変更
                    .DefaultCellStyle.BackColor = CLlBackColor_Difference
                    '文字色を変更
                    .DefaultCellStyle.ForeColor = CLlForeColor_Difference
                    '##S EMC-1012-029 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                ElseIf CllControl.PDIcBeforeTableList(strTableName).PBLnPrimaryKey = False Then
                    '主キーが存在しない場合
                    '背景色を変更
                    .DefaultCellStyle.BackColor = CLlBackColor_NoPrimaryKey
                    '文字色を変更
                    .DefaultCellStyle.ForeColor = CLlForeColor_NoPrimaryKey
                    '##S EMC-1012-029
                End If
            End With
        Next

        '差分テーブルフラグON
        BlnMaster_DiffTableFlg = True

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' レコード表示設定処理
    ''' </summary>
    ''' <param name="pmvdgvTarget">対象</param>
    ''' <param name="pmvblnVisibleFlg"></param>
    ''' <returns>正常終了=csINTFunction_Ok、処理中断=csINTFunction_Cancel</returns>
    ''' <remarks></remarks>
    Private Function MIntSetVisivleRecord(
                        ByVal pmvdgvTarget As DataGridView,
                        ByVal pmvblnVisibleFlg As Boolean
                            ) As Integer

        Dim bdsTarget As New BindingSource

        With pmvdgvTarget
            'フィールド名確認
            If .Columns.Contains(csSTRFieldName_DifferenceStatus) = False Then
                '含まない場合

                '処理中断
                Return csINTFunction_Cancel
            End If

            'データソースを設定
            bdsTarget.DataSource = .DataSource
        End With

        With bdsTarget
            '設定確認
            If pmvblnVisibleFlg = True Then
                '非表示ONの場合
                Dim strFilter As String = csSTRFieldName_DifferenceStatus & " <> ''"
                'フィルタ設定
                .Filter = strFilter
            Else
                '上記以外
                'フィルタ解除
                Call .RemoveFilter()
            End If
        End With

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' テーブル表示設定処理
    ''' </summary>
    ''' <param name="pmvdgvTarget">対象データグリッドビュー</param>
    ''' <param name="pmvblnVisibleFlg">表示フラグ</param>
    ''' <returns>正常終了=csINTFunction_Ok</returns>
    ''' <remarks></remarks>
    Private Function MIntSetVisivleTable(
                        ByVal pmvdgvTarget As DataGridView,
                        ByVal pmvblnVisibleFlg As Boolean
                            ) As Integer

        Dim rowTarget As DataGridViewRow

        '設定確認
        If pmvblnVisibleFlg = True Then
            '非表示ONの場合
            For Each rowTarget In pmvdgvTarget.Rows
                With rowTarget
                    '文字色確認
                    '##S EMC-1012-030 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                    '##                    If .DefaultCellStyle.ForeColor <> CLlForeColor_Difference Then
                    If .DefaultCellStyle.ForeColor = CLlForeColor_Default Then
                        '##E EMC-1012-030
                        'CurrentCellの行確認
                        If Not (pmvdgvTarget.CurrentCell Is Nothing) AndAlso pmvdgvTarget.CurrentCell.RowIndex = .Index Then
                            'CurrentCellの設定を削除
                            pmvdgvTarget.CurrentCell = Nothing
                        End If
                        '非表示
                        .Visible = False
                    End If
                End With
            Next
        Else
            '上記以外
            For Each rowTarget In pmvdgvTarget.Rows
                '表示
                rowTarget.Visible = True
            Next
        End If

        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' 内容詳細画面オープン処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubOpenDataInfo()

        Dim intResult As DialogResult
        Dim frmDataInfo As frmDataInfo

        '内容詳細画面
        frmDataInfo = New frmDataInfo(CllDataControl)
        Try
            intResult = frmDataInfo.ShowDialog(Me)
        Catch ex As Exception
            'エラーメッセージ表示処理
            Call MSUbDisplayExceptionMessage(ex)
        Finally
            frmDataInfo = Nothing
        End Try

    End Sub

    ''' <summary>
    ''' バックグラウンド実行処理
    ''' </summary>
    ''' <param name="pmvobjStartupParameter">処理開始時パラメータ</param>
    ''' <remarks></remarks>
    Private Sub MSubBackground(ByVal pmvobjStartupParameter As Object)

        'プログレスバーの初期化
        Call MSubInitProgressBar()

        'バックグラウンド開始時フォーム設定処理
        Call MSubSetFrmStartBackground()

        'バックグラウンド処理
        Call bgwBackground.RunWorkerAsync(pmvobjStartupParameter)

    End Sub

    ''' <summary>
    ''' カレントセル設定処理
    ''' </summary>
    ''' <param name="pmvdgvTo">選択先データグリッドビュー</param>
    ''' <param name="pmvdgvFrom">選択元データグリッドビュー</param>
    ''' <returns>正常終了=csINTFunction_Ok、処理中断=csINTFunction_Cancel</returns>
    ''' <remarks></remarks>
    Private Function MIntSettingCurrentCell(
                        ByVal pmvdgvTo As DataGridView,
                        ByVal pmvdgvFrom As DataGridView
                            ) As Integer

        Dim intFromRowIndex As Integer
        Dim rowFrom As DataGridViewRow
        Dim intFromColIndex As Integer
        Dim strFromColName As String
        Dim strFilter As String
        Dim strValue As String
        Dim dicPrimaryKey As New Dictionary(Of String, String)
        Dim dttTo As DataTable
        Dim intToRowIndex As Integer
        Dim intToRowMaxIndex As Integer
        Dim blnMatchFlg As Boolean

        'データチェック
        With CllDataControl
            If .PDIcPrimaryKeyInfo Is Nothing _
            OrElse .PDGvBeforeRecord Is Nothing _
            OrElse .PDGvAfterRecord Is Nothing Then
                '処理中断
                Return csINTFunction_Cancel
            End If
        End With

        '選択中のセル情報を取得
        With pmvdgvFrom
            'レコード数確認
            If .Rows.Count = 0 Then
                '処理中断
                Return csINTFunction_Cancel
            End If
            '選択セルの確認
            If .CurrentCell Is Nothing Then
                '処理中断
                Return csINTFunction_Cancel
            End If

            '選択セルの行を取得
            intFromRowIndex = .SelectedCells(0).RowIndex
            rowFrom = .Rows(intFromRowIndex)
            '選択セルの列インデックスを取得
            intFromColIndex = .SelectedCells(0).ColumnIndex
            '選択セルの列名を取得
            strFromColName = .Columns(intFromColIndex).Name
        End With

        '対象データテーブルを確認
        dttTo = CType(pmvdgvTo.DataSource, DataTable)
        With dttTo
            'レコード数が0
            If .Rows.Count = 0 Then
                '処理中断
                Return csINTFunction_Cancel
            End If
            '対象列を含まない
            If .Columns.Contains(strFromColName) = False Then
                '処理中断
                Return csINTFunction_Cancel
            End If
        End With

        '検索リスト作成
        'フィルタ文字列作成
        strFilter = vbNullString
        For Each cllPrimaryKeyInfo As classlPrimaryKeyInfo In CllDataControl.PDIcPrimaryKeyInfo.Values
            With cllPrimaryKeyInfo
                If strFilter <> vbNullString Then
                    strFilter &= " AND "
                End If
                strValue = rowFrom.Cells(.PSTrCOLUMN_NAME).Value.ToString
                strFilter &= .PSTrCOLUMN_NAME & " = '" & strValue & "'"
                Call dicPrimaryKey.Add(.PSTrCOLUMN_NAME, strValue)
            End With
        Next

        '対象データを確認
        With dttTo
            If .Select(strFilter).Length = 0 Then
                '処理中断
                Return csINTFunction_Cancel
            End If
        End With

        '対象行検索
        intToRowMaxIndex = pmvdgvTo.RowCount - 1
        For intToRowIndex = 0 To intToRowMaxIndex
            '一致フラグON
            blnMatchFlg = True
            '主キー確認
            For Each kvpPrimaryKey In dicPrimaryKey
                With kvpPrimaryKey
                    '主キーの値取得
                    strValue = pmvdgvTo.Rows(intToRowIndex).Cells(.Key).Value.ToString
                    '対象行でない場合
                    If strValue <> .Value Then
                        '一致フラグOFF
                        blnMatchFlg = False
                        '主キーのループ終了
                        Exit For
                    End If
                End With
            Next
            '一致フラグ確認
            If blnMatchFlg = True Then
                '対象セル選択
                pmvdgvTo.CurrentCell = pmvdgvTo.Rows(intToRowIndex).Cells(strFromColName)
                '行検索ループ終了
                Exit For
            End If
        Next intToRowIndex

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' 待ちボタン　開始処理
    ''' </summary>
    ''' <param name="pmvcmdTarget">対象ボタン</param>
    ''' <remarks></remarks>
    Private Sub MSubWaitButtonStart(ByVal pmvcmdTarget As Button)
        With pmvcmdTarget
            '非活性
            .Enabled = False
            '待ち
            .BackColor = CLlBackColor_WaitButton
        End With
    End Sub

    ''' <summary>
    ''' 待ちボタン　終了処理
    ''' </summary>
    ''' <param name="pmvcmdTarget">対象ボタン</param>
    ''' <remarks></remarks>
    Private Sub MSubWaitButtonEnd(ByVal pmvcmdTarget As Button)
        With pmvcmdTarget
            '活性
            .Enabled = True
            'デフォルト
            .BackColor = CLlBackColor_DefaultButton
        End With
    End Sub

    ''' <summary>
    ''' 処理開始時フォーム設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetFrmStart()

        Dim blnEnabledFlg As Boolean

        '全フォーム：非活性
        blnEnabledFlg = False
        Call MSubSetControlsSetting(Controls, blnEnabledFlg)

        'マウスカーソル：待機
        Me.Cursor = Cursors.WaitCursor

    End Sub

    ''' <summary>
    ''' 処理終了時フォーム設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetFrmEnd()

        Dim blnEnabledFlg As Boolean

        '全フォーム：活性
        blnEnabledFlg = True
        Call MSubSetControlsSetting(Controls, blnEnabledFlg)

        'マウスカーソル：デフォルト
        Me.Cursor = Cursors.Default

    End Sub

    '##S EMC-1012-031 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    ''' <summary>
    ''' キー選択モードの切り替え
    ''' </summary>
    ''' <param name="pmvblnFlag"></param>
    ''' <remarks></remarks>
    Private Sub MSubKeySelectionMode(ByVal pmvblnFlag As Boolean)

        Dim intReturn As Integer

        'キー選択フレーム
        fraKeySettings.Visible = pmvblnFlag
        dgvKeySettings.Rows.Clear()
        'テーブル相違表示チェックボックス
        chkTableDiffer.Visible = Not pmvblnFlag
        'デフォルト表示説明ラベル
        lblDefault.Visible = Not pmvblnFlag
        lblDifference.Visible = Not pmvblnFlag
        '差分表示説明ラベル
        lblDefaultDetail.Visible = Not pmvblnFlag
        lblDifferenceDetail.Visible = Not pmvblnFlag

        '結果出力ボタン
        cmdDiffResult.Enabled = Not pmvblnFlag

        '証明出力ボタン
        cmdCertificate.Enabled = Not pmvblnFlag

        If pmvblnFlag = True Then
            'フィールド一覧を描画する
            intReturn = MINtShowTableLayout(dgvTable.SelectedRows.Item(0).Cells(clmTableName.Index).Value.ToString)
        End If

    End Sub

    ''' <summary>
    ''' テーブルレイアウトを表示する
    ''' </summary>
    ''' <returns>
    '''  正常 - csINTFunction_Ok
    '''  異常 - csINTFunction_Error
    '''  例外 - csINTFunction_Exception
    ''' </returns>
    ''' <remarks>
    ''' テーブルレイアウトを比較元から取得し
    ''' キー設定データグリッドへ表示する。</remarks>
    Private Function MINtShowTableLayout(ByVal pmvstrTableName As String) As Integer

        Dim intReturn As Integer
        Dim adorecBefore As ADODB.Recordset = Nothing
        Dim cllTableInfo As classlTableInfo = CllControl.PDIcBeforeTableList(pmvstrTableName)
        intReturn = CllControl.MINtGetTableLayOut(pmvstrTableName, adorecBefore)

        Dim intCounter As Integer
        dgvKeySettings.Rows.Clear()
        '##S 20250402 ctc)堤 (機能修正:MDBフィールド順通りにソート)
        adorecBefore.Sort = "ORDINAL_POSITION"
        '##E 20250402
        Do Until adorecBefore.EOF
            dgvKeySettings.Rows.Add()
            dgvKeySettings.Rows(intCounter).Cells(clmSelectBox.Index).Value = False
            If cllTableInfo.PDIcCustomKey.ContainsKey(adorecBefore.Fields("Column_Name").Value.ToString) Then
                dgvKeySettings.Rows(intCounter).Cells(clmSelectBox.Index).Value = True
            End If
            dgvKeySettings.Rows(intCounter).Cells(clmPrimary.Index).Value = ""
            If cllTableInfo.PDIcPrimaryKeyInfo.ContainsKey(adorecBefore.Fields("Column_Name").Value.ToString) Then
                dgvKeySettings.Rows(intCounter).Cells(clmPrimary.Index).Value = "○"
            End If
            dgvKeySettings.Rows(intCounter).Cells(clmFieldName.Index).Value = adorecBefore.Fields("Column_Name").Value.ToString
            dgvKeySettings.Rows(intCounter).Cells(clmDataType.Index).Value = CllControl.MSTrTranslateFromConstantToDataType(CType(adorecBefore.Fields("DATA_TYPE").Value, ADODB.DataTypeEnum))
            dgvKeySettings.Rows(intCounter).Cells(clmDescription.Index).Value = adorecBefore.Fields("Description").Value.ToString
            adorecBefore.MoveNext()
            intCounter += 1
        Loop

        Return csINTFunction_Ok

    End Function

    '##E EMC-1012-031 
#End Region

#Region "バックグラウンド処理"

    ''' <summary>
    ''' 主処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub bgwBackground_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bgwBackground.DoWork

        Dim intReturn As Integer

        Dim drBefore As IDataReader
        Dim drAfter As IDataReader

        Dim intRecordCount_Before As Integer = 0
        Dim intRecordCount_After As Integer = 0

        Dim lstResultDataTable As New List(Of DataTable)

        Try
            Select Case True
                Case TypeOf e.Argument Is Dictionary(Of String, String)
                    'Dictionary型の場合：テーブルリスト取得後

                    Dim dicTableList As Dictionary(Of String, String) = CType(e.Argument, Dictionary(Of String, String))
                    Dim strTableName As String

                    Dim blnFirstFlg As Boolean = True
                    Dim dicTargetTableInfo As classlTableInfo
                    Dim dicPrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo)

                    Dim colResultList As New Collection
                    Dim dicResultTableName As New Dictionary(Of String, String)

                    '処理件数確認
                    'テーブルリストを1つずつ読み込む
                    For Each strTableName In dicTableList.Keys
                        'レコード数を取得
                        intReturn = CllControl.MINtGetRecordCount(strTableName, intRecordCount_Before, intRecordCount_After)
                        If intReturn <> csINTFunction_Ok Then
                            'なんか書きます　畔柳

                        End If

                        '合計レコード数を更新
                        LngMaster_TotalRecordCount += intRecordCount_Before + intRecordCount_After
                    Next

                    '主処理
                    'テーブルリストを1つずつ読み込む
                    For Each strTableName In dicTableList.Keys

                        'キャンセル確認
                        If bgwBackground.CancellationPending = True Then
                            'キャンセルの場合

                            'キャンセル設定
                            e.Cancel = True
                            'ループ中断
                            Exit For
                        End If

                        'レコードセット初期化
                        drBefore = Nothing
                        drAfter = Nothing

                        'レコードセット取得
                        intReturn = CllControl.MINtSearch(strTableName, drBefore, drAfter)

                        '初回フラグ確認
                        If blnFirstFlg = True Then
                            '初回

                            Dim dttBefore As DataTable = Nothing
                            Dim dttAfter As DataTable = Nothing

                            'データソース取得処理
                            intReturn = MIntGetDataSource(strTableName, drBefore, drAfter, dttBefore, dttAfter)

                            'なんかここの書き方が気に入らないので後で直すかも　畔柳
                            'MIntGetDataSourceの中でデータソース取得と比較を同時にやっているので、intReturnの意味がわかりにくい

                            '結果テーブル名ディクショナリへ追加
                            If intReturn = csINTFunction_Ok Then
                                Call dicResultTableName.Add(strTableName, strTableName)
                            End If


                            '結果データテーブルリストへ追加
                            Call lstResultDataTable.Add(dttBefore)
                            Call lstResultDataTable.Add(dttAfter)

                            '結果データテーブルリストを結果コレクションへ追加
                            Call colResultList.Add(lstResultDataTable, csStrMaster_BgResult_Key_Record)

                            '初回フラグOFF
                            blnFirstFlg = False
                        Else
                            '2回目以降

                            With CllControl
                                'テーブル情報確認
                                If .PDIcBeforeTableList.ContainsKey(strTableName) = True Then
                                    'テーブル(前)に存在する場合

                                    'テーブル(前)からテーブル情報取得
                                    dicTargetTableInfo = .PDIcBeforeTableList(strTableName)
                                Else
                                    '上記以外

                                    'テーブル(後)からテーブル情報取得
                                    dicTargetTableInfo = .PDIcAfterTableList(strTableName)
                                End If
                            End With
                            '##S EMC-1012-032 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
                            '##                            '主キー情報取得
                            '##                            dicPrimaryKey = dicTargetTableInfo.PDIcPrimaryKey
                            '主キー情報取得
                            Dim intCount As Integer
                            For intCount = 0 To dgvTable.Rows.Count - 1
                                If dgvTable.Rows(intCount).Cells(clmTableName.Index).Value.ToString = strTableName Then Exit For
                            Next
                            Select Case dgvTable.Rows(intCount).Cells(clmPrimaryKey.Index).Value.ToString
                                Case csSTrComparisonTarget_PrimaryKey
                                    dicPrimaryKey = dicTargetTableInfo.PDIcPrimaryKeyInfo
                                Case csSTrComparisonTarget_CustomKey
                                    'カスタムキーは後回し　畔柳
                                    'dicPrimaryKey = dicTargetTableInfo.PDIcCustomKey
                                Case csSTrComparisonTarget_NoSetting
                                    dicPrimaryKey = Nothing
                                Case Else
                                    dicPrimaryKey = Nothing
                            End Select
                            '##E EMC-1012-032 
                            'テーブルリスト差分確認処理
                            intReturn = MIntDiffTableList(strTableName, dicPrimaryKey, drBefore, drAfter, intRecordCount_Before, intRecordCount_After)
                            '結果確認
                            If intReturn = csINTFunction_Ok Then
                                '結果テーブル名ディクショナリへ追加
                                Call dicResultTableName.Add(strTableName, strTableName)
                            End If
                        End If
                    Next

                    '結果テーブル名ディクショナリを結果コレクションへ追加
                    Call colResultList.Add(dicResultTableName, csStrMaster_BgResult_Key_Table)
                    '正常終了
                    e.Result = colResultList

                Case TypeOf e.Argument Is String
                    'String列の場合：データテーブル取得後

                    Dim strTableName As String = CStr(e.Argument)
                    Dim dttBefore As DataTable = Nothing
                    Dim dttAfter As DataTable = Nothing

                    'レコードセット初期化
                    drBefore = Nothing
                    drAfter = Nothing

                    'レコードセット取得
                    intReturn = CllControl.MINtSearch(strTableName, drBefore, drAfter)

                    'キャンセルの場合
                    If bgwBackground.CancellationPending = True Then
                        'キャンセル設定
                        e.Cancel = True
                        'Select中断
                        Exit Select
                    End If

                    '処理件数確認
                    'レコード数を取得
                    intReturn = CllControl.MINtGetRecordCount(strTableName, intRecordCount_Before, intRecordCount_After)
                    If intReturn <> csINTFunction_Ok Then
                        'なんか書きます　畔柳
                    End If


                    '合計レコード数を更新
                    LngMaster_TotalRecordCount += intRecordCount_Before + intRecordCount_After

                    '主処理
                    'データソース取得処理
                    intReturn = MIntGetDataSource(strTableName, drBefore, drAfter, dttBefore, dttAfter)

                    '結果データテーブルリストへ追加
                    Call lstResultDataTable.Add(dttBefore)
                    Call lstResultDataTable.Add(dttAfter)

                    '正常終了
                    e.Result = lstResultDataTable
                Case Else
                    '上記以外

                    '異常終了
                    e.Result = Nothing
            End Select
        Catch ex As Exception
            '異常終了
            e.Result = Nothing
        End Try

    End Sub

    ''' <summary>
    ''' 進行状況表示処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub bgwBackground_ProgressChanged(ByVal sender As Object, ByVal e As System.ComponentModel.ProgressChangedEventArgs) Handles bgwBackground.ProgressChanged

        Dim intResult As Integer = CInt(e.ProgressPercentage)

        With prbBackground
            '設定値確認
            If .Minimum <= intResult AndAlso intResult <= .Maximum Then
                '設定値反映
                .Value = intResult
            End If
        End With

    End Sub

    ''' <summary>
    ''' 後処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub bgwBackground_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bgwBackground.RunWorkerCompleted

        Dim intReturn As Integer

        Dim lstResultDataTable As List(Of DataTable)
        Dim dttBefore As DataTable
        Dim dttAfter As DataTable

        '結果確認
        Select Case True

            Case e.Cancelled
                'キャンセル

                'テーブル確認済みフラグ確認
                If BlnMaster_TableCheckedFlg = False Then
                    'フラグOFFの場合

                    'テーブルをクリア
                    Call dgvTable.Columns.Clear()

                    '差分テーブルフラグOFF
                    BlnMaster_DiffTableFlg = False
                    '差分レコードフラグOFF
                    BlnMaster_DiffRecordFlg = False
                Else
                    '上記以外

                    'レコードをクリアする
                    Call dgvRecord1.Columns.Clear()
                    Call dgvRecord2.Columns.Clear()
                End If

            Case Not (e.Error Is Nothing)
                '異常終了

            Case Else
                '上記以外

                Select Case True
                    Case TypeOf e.Result Is Collection
                        'Dictionary型の場合

                        Dim colResultList As Collection = CType(e.Result, Collection)
                        Dim dicResultTableName As Dictionary(Of String, String)

                        'Table
                        If colResultList.Contains(csStrMaster_BgResult_Key_Table) = True Then
                            'テーブル名ディクショナリ取得
                            dicResultTableName = CType(colResultList(csStrMaster_BgResult_Key_Table), Dictionary(Of String, String))

                            'テーブルリスト変更処理
                            intReturn = MIntChangeTableList(dicResultTableName)
                        End If

                        'Record
                        If colResultList.Contains(csStrMaster_BgResult_Key_Record) = True Then
                            'データテーブルリスト取得
                            lstResultDataTable = CType(colResultList(csStrMaster_BgResult_Key_Record), List(Of DataTable))
                            dttBefore = lstResultDataTable(0)
                            dttAfter = lstResultDataTable(1)

                            'データソース設定処理
                            'テーブル(前)
                            intReturn = MIntSetDataSource(dgvRecord1, dttBefore)
                            'テーブル(後)
                            intReturn = MIntSetDataSource(dgvRecord2, dttAfter)
                        End If

                        'テーブル確認済みフラグON
                        BlnMaster_TableCheckedFlg = True

                    Case TypeOf e.Result Is List(Of DataTable)
                        'List型の場合

                        lstResultDataTable = CType(e.Result, List(Of DataTable))
                        dttBefore = lstResultDataTable(0)
                        dttAfter = lstResultDataTable(1)

                        'データソース設定処理
                        'テーブル(前)
                        intReturn = MIntSetDataSource(dgvRecord1, dttBefore)
                        'テーブル(後)
                        intReturn = MIntSetDataSource(dgvRecord2, dttAfter)

                    Case Else
                        '上記以外

                End Select

        End Select

        'バックグラウンド終了時フォーム設定処理
        Call MSubSetFrmEndBackground()

    End Sub

    Private Sub bgwBackground_Disposed(sender As Object, e As EventArgs) Handles bgwBackground.Disposed

    End Sub

#End Region
End Class