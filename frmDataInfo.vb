''' <summary>
''' 内容詳細画面
''' </summary>
''' <remarks></remarks>
Public Class frmDataInfo
#Region "宣言"
    ''' <summary>
    ''' データコントロールクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllDataInfo_DataControl As classlDataControl

    Private Const csStrDataInfo_FullwidthSpace As String = "　"
    Private Const csStrDataInfo_HalfwidthSpace As String = " "

#Region "フォームサイズ"
    'Form
    Private Const csIntDataInfo_Frm_Width_Min As Integer = 600
    Private Const csIntDataInfo_Frm_Height_Min As Integer = 420

    'RichTextBox
    Private Const csIntDataInfo_Rtxb_Width_Min As Integer = 560
    Private Const csIntDataInfo_Rtxb_Height_Min As Integer = 155
    '1
    Private Const csIntDataInfo_Rtxb1_Location_X As Integer = 12
    Private Const csIntDataInfo_Rtxb1_Location_Y As Integer = 12
    '2
    Private Const csIntDataInfo_Rtxb2_Location_X As Integer = 12
    Private Const csIntDataInfo_Rtxb2_Location_Y As Integer = 173
#End Region

#End Region

#Region "コンストラクター"
    ''' <summary>
    ''' 新規オブジェクト インスタンスを作成します。
    ''' </summary>
    ''' <param name="pmrcllDataControl"></param>
    ''' <remarks></remarks>
    Public Sub New(ByRef pmrcllDataControl As classlDataControl)

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。
        CllDataInfo_DataControl = pmrcllDataControl
    End Sub

    ''' <summary>
    ''' インスタンスを解放します。
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub Finalize()
        CllDataInfo_DataControl = Nothing

        MyBase.Finalize()
    End Sub
#End Region

#Region "イベント"
    ''' <summary>
    ''' 画面読込
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub frmDataInfo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'テキストボックス設定処理
        Call MSubSetTextBox()
        'ラジオボタン設定処理
        Call MSubSetRadioButton()
    End Sub

    ''' <summary>
    ''' 閉じるボタン クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        DialogResult = DialogResult.OK
        Close()
    End Sub

    ''' <summary>
    ''' Byte比較ボタン　クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub rdbByte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdbByte.Click
        Dim intReturn As Integer

        '色リセット処理
        Call MSubResetColor()
        'テーブル(前)、テーブル(後)
        intReturn = MIntDiffByte(rtxbDataInfo1, rtxbDataInfo2)

        '全角・半角スペースの色見本は非表示
        lblFullwidthSpace.Visible = False
        lblHalfwidthSpace.Visible = False
    End Sub

    ''' <summary>
    ''' 詳細比較ボタン　クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub rdbDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdbDetail.Click
        Dim intReturn As Integer

        '色リセット処理
        Call MSubResetColor()
        'テーブル(前)
        intReturn = MIntDiffDetail(rtxbDataInfo1, rtxbDataInfo2)
        'テーブル(後)
        intReturn = MIntDiffDetail(rtxbDataInfo2, rtxbDataInfo1)

        '全角・半角スペースの色見本は表示
        lblFullwidthSpace.Visible = True
        lblHalfwidthSpace.Visible = True
    End Sub

    ''' <summary>
    ''' XML比較ボタン　クリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub rdbXml_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdbXml.Click
        Dim intReturn As Integer

        '色リセット処理
        Call MSubResetColor()
        'テーブル(前)
        intReturn = MIntDiffXml(rtxbDataInfo1, rtxbDataInfo2)
        'テーブル(後)
        intReturn = MIntDiffXml(rtxbDataInfo2, rtxbDataInfo1)

        '全角・半角スペースの色見本は表示
        lblFullwidthSpace.Visible = True
        lblHalfwidthSpace.Visible = True
    End Sub

    ''' <summary>
    ''' フォーム　サイズ変更
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub frmDataInfo_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged
        Dim intAddWidth As Integer = Me.Width - csIntDataInfo_Frm_Width_Min
        Dim intAddHeight As Integer = Me.Height - csIntDataInfo_Frm_Height_Min

        '1
        With rtxbDataInfo1
            .Width = csIntDataInfo_Rtxb_Width_Min + intAddWidth
            .Height = csIntDataInfo_Rtxb_Height_Min + CInt(intAddHeight / 2)
        End With

        '2
        With rtxbDataInfo2
            .Width = csIntDataInfo_Rtxb_Width_Min + intAddWidth
            .Height = csIntDataInfo_Rtxb_Height_Min + CInt(intAddHeight / 2)
            .Location = New Point(csIntDataInfo_Rtxb2_Location_X, csIntDataInfo_Rtxb2_Location_Y + CInt(intAddHeight / 2))
        End With

    End Sub
#End Region

#Region "メソッド"
    ''' <summary>
    ''' テキストボックス設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetTextBox()

        Dim intReturn As Integer

        With CllDataInfo_DataControl
            'データ(前)
            intReturn = MIntSetText(rtxbDataInfo1, .PDGvBeforeRecord)
            'データ(後)
            intReturn = MIntSetText(rtxbDataInfo2, .PDGvAfterRecord)
        End With

        'テーブル(前)、テーブル(後)
        intReturn = MIntDiffByte(rtxbDataInfo1, rtxbDataInfo2)

    End Sub

    ''' <summary>
    ''' 色リセット処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubResetColor()
        With rtxbDataInfo1
            .Select(0, .TextLength)
            .SelectionBackColor = CLlBackColor_Default
            .SelectionColor = CLlForeColor_Default
        End With
        With rtxbDataInfo2
            .Select(0, .TextLength)
            .SelectionBackColor = CLlBackColor_Default
            .SelectionColor = CLlForeColor_Default
        End With
    End Sub

    ''' <summary>
    ''' テキスト設定処理
    ''' </summary>
    ''' <param name="pmvrtxbTargetTextBox">対象テキストボックス</param>
    ''' <param name="pmvdgvTargetView">対象データグリッドビュー</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Private Function MIntSetText( _
                    ByVal pmvrtxbTargetTextBox As RichTextBox, _
                    ByVal pmvdgvTargetView As DataGridView _
                        ) As Integer

        Dim strValue As String = vbNullString

        Try
            '名前確認
            If pmvdgvTargetView.Name = CllDataInfo_DataControl.PSTrSelectedDataGridViewName Then
                '一致する場合

                '選択セルの値を取得
                strValue = pmvdgvTargetView.SelectedCells(0).Value.ToString()
            Else
                '上記以外

                Dim dttTarget As DataTable = CType(pmvdgvTargetView.DataSource, DataTable).Copy
                Dim dgvBase As DataGridView
                Dim rowBase As DataGridViewRow
                Dim intBaseRowIndex As Integer
                Dim dicPrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo)
                Dim strFilter As String = vbNullString
                Dim intTargetColIndex As Integer
                Dim strTargetColName As String

                '各種設定を取得
                With CllDataInfo_DataControl
                    'データテーブル
                    If .PDGvBeforeRecord.Name = .PSTrSelectedDataGridViewName Then
                        'テーブル(前)
                        dgvBase = .PDGvBeforeRecord
                    Else
                        'テーブル(後)
                        dgvBase = .PDGvAfterRecord
                    End If
                    '主キー
                    dicPrimaryKey = .PDIcPrimaryKeyInfo
                End With

                '設定から選択セル情報を取得
                With dgvBase
                    '選択セルの行を取得
                    intBaseRowIndex = .SelectedCells(0).RowIndex
                    rowBase = .Rows(intBaseRowIndex)
                    '選択セルの列インデックスを取得
                    intTargetColIndex = .SelectedCells(0).ColumnIndex
                    '選択セルの列名を取得
                    strTargetColName = .Columns(intTargetColIndex).Name
                End With

                'フィルタ文字列作成
                For Each cllPrimaryKeyInfo As classlPrimaryKeyInfo In dicPrimaryKey.Values
                    With cllPrimaryKeyInfo
                        If strFilter <> vbNullString Then
                            strFilter &= " AND "
                        End If
                        strFilter &= .PSTrCOLUMN_NAME & " = '" & rowBase.Cells(.PSTrCOLUMN_NAME).Value.ToString & "'"
                    End With
                Next

                '対象データを確認
                With dttTarget
                    'レコードが1件以上
                    If .Rows.Count > 0 Then
                        '対象レコードが1件
                        If .Select(strFilter).Length = 1 Then
                            '存在する場合
                            strValue = .Select(strFilter)(0)(strTargetColName).ToString
                        End If
                    End If
                End With

            End If

            '文字列を取得できた場合
            If Not (strValue Is vbNullString) Then
                With pmvrtxbTargetTextBox
                    '文字列を設定
                    .Text = strValue
                    '選択
                    Call .Select(strValue.Length, 0)
                End With
            End If

            '正常終了
            Return csINTFunction_Ok
        Catch ex As Exception

            '異常終了
            Return csINTFunction_Error
        End Try
    End Function

    ''' <summary>
    ''' ラジオボタン設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetRadioButton()

        'XML比較が実装されるまでは非表示
        rdbXml.Visible = False

        'Byte比較を選択
        rdbByte.Checked = True

        '全角・半角スペースの色見本は非表示
        lblFullwidthSpace.Visible = False
        lblHalfwidthSpace.Visible = False

    End Sub

    ''' <summary>
    ''' Byte比較処理
    ''' </summary>
    ''' <param name="pmvrtxbBefore">テキストボックス(前)</param>
    ''' <param name="pmvrtxbAfter">テキストボックス(後)</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Private Function MIntDiffByte( _
                        ByVal pmvrtxbBefore As RichTextBox, _
                        ByVal pmvrtxbAfter As RichTextBox
                            ) As Integer

        Dim rtxbLongText As RichTextBox
        Dim rtxbShortText As RichTextBox

        Dim strLongText As String
        Dim strShortText As String
        Dim strLongByte As String
        Dim strShortByte As String

        Dim intLongLength As Integer
        Dim intShortLength As Integer
        Dim intIndex As Integer

        Try
            'テキストの長さを確認
            If pmvrtxbBefore.Text.Length > pmvrtxbAfter.Text.Length Then
                rtxbLongText = pmvrtxbBefore
                rtxbShortText = pmvrtxbAfter
            Else
                rtxbLongText = pmvrtxbAfter
                rtxbShortText = pmvrtxbBefore
            End If

            '設定値を取得
            strLongText = rtxbLongText.Text
            strShortText = rtxbShortText.Text
            intLongLength = strLongText.Length
            intShortLength = strShortText.Length

            '1桁ずつ読み込む
            For intIndex = 1 To intShortLength

                strLongByte = Mid(strLongText, intIndex, 1)
                strShortByte = Mid(strShortText, intIndex, 1)

                'バイト比較
                If strLongByte <> strShortByte Then
                    '不一致の場合

                    'テーブル(前)
                    With rtxbDataInfo1
                        '確認した文字を選択
                        Call .Select(intIndex - 1, 1)
                        '選択中の文字を赤へ変更
                        .SelectionColor = CLlForeColor_Difference
                    End With

                    'テーブル(後)
                    With rtxbDataInfo2
                        '確認した文字を選択
                        Call .Select(intIndex - 1, 1)
                        '選択中の文字を赤へ変更
                        .SelectionColor = CLlForeColor_Difference
                    End With
                End If
            Next intIndex

            '桁数確認
            If intIndex <= intLongLength Then
                'あふれた分をすべて差異とする
                With rtxbLongText
                    '文字を選択
                    Call .Select(intIndex - 1, intLongLength - (intIndex - 1))
                    '選択中の文字を赤へ変更
                    .SelectionColor = CLlForeColor_Difference
                End With
            End If

            '正常終了
            Return csINTFunction_Ok
        Catch ex As Exception

            '異常終了
            Return csINTFunction_Error
        End Try

    End Function

    ''' <summary>
    ''' 詳細比較処理
    ''' </summary>
    ''' <param name="pmvrtxbTarget">対象テキストボックス</param>
    ''' <param name="pmvrtxbBase">比較元テキストボックス</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks>
    ''' 対象文字列が比較元文字列に含まれるか、前後10Byteの範囲で検索する。
    ''' 一致した情報は比較元確認済み情報ディクショナリへ格納し、同じ文字での重複を防ぐ。
    ''' 最後に入れ違い確認処理を実施する。
    ''' </remarks>
    Private Function MIntDiffDetail( _
                        ByVal pmvrtxbTarget As RichTextBox, _
                        ByVal pmvrtxbBase As RichTextBox
                            ) As Integer

        Dim intReturn As Integer
        Dim strTargetText As String = pmvrtxbTarget.Text
        Dim strBaseText As String = pmvrtxbBase.Text
        Dim strTargetValue As String
        Dim strBaseValue As String
        Dim blnMatchFlg As Boolean

        Dim intTargetIndex As Integer
        Dim intTargetMaxIndex As Integer = strTargetText.Length
        Dim intBaseIndex As Integer
        Dim intBaseStartIndex As Integer
        Dim intBaseEndIndex As Integer

        Dim dicBaseCheckedData As New Dictionary(Of Integer, String)    '比較元確認済み情報ディクショナリ(Key=Index,Value=文字)

        Dim lstTargetCheckedIndex As New List(Of Integer)               '対象確認済みインデックスリスト
        Dim lstBaseCheckedIndex As New List(Of Integer)                 '比較元確認済みインデックスリスト

        Const csintByteRange As Integer = 10                            '許容するByte数

        Try
            '先頭バイトから比較して、差異があれば文字色を変更する
            For intTargetIndex = 1 To intTargetMaxIndex

                '対象の文字を取得
                strTargetValue = Mid(strTargetText, intTargetIndex, 1)

                Select Case strTargetValue

                    Case csStrDataInfo_FullwidthSpace
                        '全角スペースの場合

                        With pmvrtxbTarget
                            '確認した文字を選択
                            Call .Select(intTargetIndex - 1, 1)
                            '選択中の背景を変更
                            .SelectionBackColor = CLlBackColor_FullwidthSpace
                            '次のループ
                            Continue For
                        End With

                    Case csStrDataInfo_HalfwidthSpace
                        '半角スペースの場合

                        With pmvrtxbTarget
                            '確認した文字を選択
                            Call .Select(intTargetIndex - 1, 1)
                            '選択中の背景を変更
                            .SelectionBackColor = CLlBackColor_HalfwidthSpace
                            '次のループ
                            Continue For
                        End With

                    Case Else
                        '上記以外

                        '一致フラグOFF
                        blnMatchFlg = False
                        '比較元の範囲を取得
                        intBaseStartIndex = intTargetIndex - csintByteRange
                        intBaseStartIndex = CInt(IIf(intBaseStartIndex <= 0, 1, intBaseStartIndex))
                        intBaseEndIndex = intTargetIndex + csintByteRange
                        '比較元を前後10バイトの範囲で1つずつ読み込む
                        For intBaseIndex = intBaseStartIndex To intBaseEndIndex

                            '比較元の文字を取得
                            strBaseValue = Mid(strBaseText, intBaseIndex, 1)
                            '文字を比較
                            If strTargetValue = strBaseValue Then
                                '一致する場合

                                'BaseのIndex確認
                                If dicBaseCheckedData.ContainsKey(intBaseIndex) = False Then
                                    '追加されていない場合

                                    'Index追加
                                    Call dicBaseCheckedData.Add(intBaseIndex, strBaseValue)
                                    Call lstTargetCheckedIndex.Add(intTargetIndex)
                                    Call lstBaseCheckedIndex.Add(intBaseIndex)

                                    '一致フラグON
                                    blnMatchFlg = True
                                    'ループ終了
                                    Exit For
                                End If
                            End If

                        Next intBaseIndex

                        '一致確認
                        If blnMatchFlg = False Then
                            '一致フラグOFFの場合
                            With pmvrtxbTarget
                                '確認した文字を選択
                                Call .Select(intTargetIndex - 1, 1)
                                '選択中の文字を赤へ変更
                                .SelectionColor = CLlForeColor_Difference
                            End With
                        End If

                End Select

            Next intTargetIndex

            '入れ違い確認処理
            intReturn = MIntCheckSwap(pmvrtxbTarget, lstTargetCheckedIndex, lstBaseCheckedIndex)

            '正常終了
            Return csINTFunction_Ok
        Catch ex As Exception

            '異常終了
            Return csINTFunction_Error
        End Try

    End Function

    ''' <summary>
    ''' 入れ違い確認処理
    ''' </summary>
    ''' <param name="pmvrtxbTarget">対象テキストボックス</param>
    ''' <param name="pmvlstTargetIndex">対象インデックス</param>
    ''' <param name="pmvlstBaseIndex">比較元インデックス</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks>
    ''' 一致した文字のインデックスを利用して順序を確認する。
    ''' 確認が完了した値の最大値より、次の値が大きい間は、インデックスが昇順であると判断する。
    ''' インデックスが昇順でない場合、入れ違いありと判断し、
    ''' 確認中の文字と、次の文字を赤色へ変更する。
    ''' </remarks>
    Private Function MIntCheckSwap(
                        ByVal pmvrtxbTarget As RichTextBox, _
                        ByVal pmvlstTargetIndex As List(Of Integer), _
                        ByVal pmvlstBaseIndex As List(Of Integer) _
                            ) As Integer

        Dim intCheckIndex As Integer
        Dim intCheckMaxIndex As Integer
        '対象
        Dim intTargetIndex1 As Integer      '確認中の値
        Dim intTargetIndex2 As Integer      '次の値
        Dim intTargetMaxIndex As Integer    '確認した値の最大値
        '比較元
        Dim intBaseIndex1 As Integer        '確認中の値
        Dim intBaseIndex2 As Integer        '次の値
        Dim intBaseMaxIndex As Integer      '確認した値の最大値

        Try
            '確認用Indexの設定
            intCheckMaxIndex = pmvlstTargetIndex.Count - 2
            intTargetMaxIndex = 0
            intBaseMaxIndex = 0
            For intCheckIndex = 0 To intCheckMaxIndex
                'Index取得
                'Target
                intTargetIndex1 = pmvlstTargetIndex(intCheckIndex)
                intTargetIndex2 = pmvlstTargetIndex(intCheckIndex + 1)
                'Base
                intBaseIndex1 = pmvlstBaseIndex(intCheckIndex)
                intBaseIndex2 = pmvlstBaseIndex(intCheckIndex + 1)

                'MaxIndexの初回設定
                If intTargetMaxIndex = 0 Then
                    intTargetMaxIndex = intTargetIndex1
                    intBaseMaxIndex = intBaseIndex1
                End If

                '順序確認
                If intTargetMaxIndex > intTargetIndex2 _
                OrElse intBaseMaxIndex > intBaseIndex2 Then
                    'Index2よりMaxIndexの方が大きい場合
                    ''MaxIndexは常にIndex1が入る想定で、
                    ''Target[12345]とBase[15234]の場合にTarget[2345]とBase[5234]を赤文字となる。

                    With pmvrtxbTarget
                        'Index1
                        '確認した文字を選択
                        Call .Select(intTargetIndex1 - 1, 1)
                        '選択中の文字を赤へ変更
                        .SelectionColor = CLlForeColor_Difference

                        'Index2
                        '確認した文字を選択
                        Call .Select(intTargetIndex2 - 1, 1)
                        '選択中の文字を赤へ変更
                        .SelectionColor = CLlForeColor_Difference
                    End With
                End If

                'MaxIndexの更新
                If intTargetMaxIndex < intTargetIndex2 Then
                    intTargetMaxIndex = intTargetIndex2
                End If
                If intBaseMaxIndex < intBaseIndex2 Then
                    intBaseMaxIndex = intBaseIndex2
                End If
            Next intCheckIndex

            '正常終了
            Return csINTFunction_Ok
        Catch ex As Exception

            '異常終了
            Return csINTFunction_Error
        End Try

    End Function

    ''' <summary>
    ''' XML比較処理
    ''' </summary>
    ''' <param name="pmvrtxbTarget">対象テキストボックス</param>
    ''' <param name="pmvrtxbBase">比較元テキストボックス</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks>作成中のため使用不可</remarks>
    Private Function MIntDiffXml( _
                        ByVal pmvrtxbTarget As RichTextBox, _
                        ByVal pmvrtxbBase As RichTextBox
                            ) As Integer
        Try

            '正常終了
            Return csINTFunction_Ok
        Catch ex As Exception

            '異常終了
            Return csINTFunction_Error
        End Try

    End Function
#End Region
End Class