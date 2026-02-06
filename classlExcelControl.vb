Imports System.Diagnostics.Eventing.Reader
Imports System.IO
Imports Microsoft.Office.Interop
Imports Windows.System

''' <summary>
''' Excelコントロールクラス
''' </summary>
''' <remarks></remarks>
Public Class classlExcelControl
#Region "宣言"
    ''' <summary>
    ''' Excelフルパス
    ''' </summary>
    ''' <remarks></remarks>
    Private StrExcelControl_ExcelFullPath As String
    ''' <summary>
    ''' テーブル名
    ''' </summary>
    ''' <remarks></remarks>
    Private StrExcelControl_TableName As String
    ''' <summary>
    ''' 差分レコード(前)
    ''' </summary>
    ''' <remarks></remarks>
    Private DttExcelControl_BeforeDiffRecord As DataTable
    ''' <summary>
    ''' 差分レコード(後)
    ''' </summary>
    ''' <remarks></remarks>
    Private DttExcelControl_AfterDiffRecord As DataTable
    ''' <summary>
    ''' 主キー
    ''' </summary>
    ''' <remarks></remarks>
    Private DicExcelControl_PrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo)
    ''' <summary>
    ''' テーブル一覧（前）
    ''' </summary>
    ''' <remarks></remarks>
    Private DicExcelControl_BeforeTableList As Dictionary(Of String, classlTableInfo)
    ''' <summary>
    ''' テーブル一覧（後）
    ''' </summary>
    ''' <remarks></remarks>
    Private DicExcelControl_AfterTableList As Dictionary(Of String, classlTableInfo)
    ''' <summary>
    ''' 差分列リスト
    ''' </summary>
    ''' <remarks></remarks>
    Private LstExcelControl_DifferenceColumn As List(Of String)
    ''' <summary>
    ''' 完了テーブル名ディクショナリ
    ''' </summary>
    ''' <remarks></remarks>
    Private DicExcelControl_CompletionTableName As Dictionary(Of Integer, String)
    ''' <summary>
    ''' プログレスバー
    ''' </summary>
    ''' <remarks></remarks>
    Private PrbExcelControl_ProgressBar As ProgressBar

#Region "Excel"
    ''' <summary>
    ''' Excelアプリケーション
    ''' </summary>
    ''' <remarks></remarks>
    Private XlappExcelControl_ExcelApplication As Excel.Application
    ''' <summary>
    ''' Excelワークブックス
    ''' </summary>
    ''' <remarks></remarks>
    Private XlwbksExcelControl_ExcelWorkBooks As Excel.Workbooks
    ''' <summary>
    ''' Excelワークブック
    ''' </summary>
    ''' <remarks></remarks>
    Private XlwbkExcelControl_ExcelWorkBook As Excel.Workbook
#End Region

#Region "定数"
    Private Const csStrExcelControl_SheetName_Default As String = "DefaultSheet"

    Private Const csStrExcelControl_AddSheetName_Before As String = "【前】"
    Private Const csStrExcelControl_AddSheetName_After As String = "【後】"
    Private Const csStrExcelControl_AddSheetName_Sql As String = "【SQL】"
#End Region

#End Region

#Region "コンストラクター"

    ''' <summary>
    ''' 新規オブジェクト インスタンスを作成します。
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        '完了テーブル名ディクショナリ
        DicExcelControl_CompletionTableName = New Dictionary(Of Integer, String)
        'プログレスバー
        PrbExcelControl_ProgressBar = Nothing

        'Excel初期化処理
        Call MSubInitExcel()
    End Sub

    ''' <summary>
    ''' インスタンスを解放します。
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub Finalize()
        '差分レコード(前)
        DttExcelControl_BeforeDiffRecord = Nothing
        '差分レコード(後)
        DttExcelControl_AfterDiffRecord = Nothing
        '主キー
        DicExcelControl_PrimaryKey = Nothing
        '差分列リスト
        LstExcelControl_DifferenceColumn = Nothing
        '完了テーブル名ディクショナリ
        DicExcelControl_CompletionTableName = Nothing
        'プログレスバー
        PrbExcelControl_ProgressBar = Nothing

        'COMオブジェクト解放処理
        Call MSubReleaseComObject(XlwbkExcelControl_ExcelWorkBook)
        XlwbkExcelControl_ExcelWorkBook = Nothing
        Call MSubReleaseComObject(XlwbksExcelControl_ExcelWorkBooks)
        XlwbksExcelControl_ExcelWorkBooks = Nothing
        Call MSubReleaseComObject(XlappExcelControl_ExcelApplication)
        XlappExcelControl_ExcelApplication = Nothing

        MyBase.Finalize()
    End Sub
#End Region

#Region "プロパティ"
    ''' <summary>
    ''' Excelフルパス
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PSTrExcelFullPath() As String
        Get
            Return StrExcelControl_ExcelFullPath
        End Get
        Set(ByVal value As String)
            StrExcelControl_ExcelFullPath = value
        End Set
    End Property
    ''' <summary>
    ''' テーブル名
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PSTrTableName() As String
        Get
            Return StrExcelControl_TableName
        End Get
        Set(ByVal value As String)
            StrExcelControl_TableName = value
        End Set
    End Property
    ''' <summary>
    ''' 差分レコード(前)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDTtBeforeDiffRecord() As DataTable
        Get
            Return DttExcelControl_BeforeDiffRecord
        End Get
        Set(ByVal value As DataTable)
            DttExcelControl_BeforeDiffRecord = value
        End Set
    End Property
    ''' <summary>
    ''' 差分レコード(後)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDTtAfterDiffRecord() As DataTable
        Get
            Return DttExcelControl_AfterDiffRecord
        End Get
        Set(ByVal value As DataTable)
            DttExcelControl_AfterDiffRecord = value
        End Set
    End Property
    ''' <summary>
    ''' 主キー
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDIcPrimaryKey As Dictionary(Of String, classlPrimaryKeyInfo)
        Get
            Return DicExcelControl_PrimaryKey
        End Get
        Set(ByVal value As Dictionary(Of String, classlPrimaryKeyInfo))
            DicExcelControl_PrimaryKey = value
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
            Return DicExcelControl_BeforeTableList
        End Get
        Set(ByVal value As Dictionary(Of String, classlTableInfo))
            DicExcelControl_BeforeTableList = value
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
            Return DicExcelControl_AfterTableList
        End Get
        Set(ByVal value As Dictionary(Of String, classlTableInfo))
            DicExcelControl_AfterTableList = value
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
            Return LstExcelControl_DifferenceColumn
        End Get
        Set(ByVal value As List(Of String))
            LstExcelControl_DifferenceColumn = value
        End Set
    End Property
    ''' <summary>
    ''' プログレスバー
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PPRbProgressBar() As ProgressBar
        Set(ByVal value As ProgressBar)
            PrbExcelControl_ProgressBar = value
        End Set
    End Property
#End Region

#Region "メソッド"
    ''' <summary>
    ''' Excel初期化処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubInitExcel()

        XlappExcelControl_ExcelApplication = New Excel.Application
        With XlappExcelControl_ExcelApplication
            XlwbksExcelControl_ExcelWorkBooks = .Workbooks

            '警告メッセージ等を非表示
            .DisplayAlerts = False
        End With
    End Sub
    ''' <summary>
    ''' Excel出力処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、処理済み=csINTFunction_End、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Public Function MINtOutputExcel() As Integer

        Dim intReturn As Integer

        Try
            With DicExcelControl_CompletionTableName

                '対象テーブルが処理済みの場合
                If .ContainsValue(StrExcelControl_TableName) = True Then
                    '処理済み
                    Return csINTFunction_End
                End If

                'Excelオープン処理
                intReturn = MIntOpenExcel()
                '結果確認
                If intReturn = csINTFunction_Ok Then
                    '正常終了の場合

                    'Excel作成処理
                    intReturn = MINtMakeExcel()
                    If intReturn = csINTFunction_Ok Then
                        '正常終了の場合

                        '保存処理
                        Call XlwbkExcelControl_ExcelWorkBook.SaveAs(StrExcelControl_ExcelFullPath)

                        '完了ファイル名に追加
                        Call .Add(.Count + 1, StrExcelControl_TableName)
                    End If
                End If
            End With
        Catch ex As Exception

            Throw
        Finally

            'Excelクローズ処理
            intReturn = MINtCloseExcel()
        End Try

        'プログレスバー
        With PrbExcelControl_ProgressBar
            .Value = .Maximum
        End With

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' Excelオープン処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntOpenExcel() As Integer

        Dim xlshsSheets As Excel.Sheets = Nothing
        Dim xlwshTarget As Excel.Worksheet = Nothing

        Try
            'Excel初期化処理
            Call MSubInitExcel()

            With XlwbksExcelControl_ExcelWorkBooks
                'Excel存在確認処理
                If File.Exists(StrExcelControl_ExcelFullPath) = True Then
                    '存在する場合

                    'Excelオープン
                    XlwbkExcelControl_ExcelWorkBook = .Open(StrExcelControl_ExcelFullPath)
                Else
                    '上記以外

                    'ワークブック追加
                    XlwbkExcelControl_ExcelWorkBook = .Add()

                    'デフォルトシートの名前を変えておく
                    'シーツ取得
                    xlshsSheets = XlwbkExcelControl_ExcelWorkBook.Worksheets
                    'デフォルトワークシート取得
                    xlwshTarget = CType(xlshsSheets(1), Excel.Worksheet)
                    xlwshTarget.Name = csStrExcelControl_SheetName_Default
                End If
            End With
        Catch ex As Exception

            Throw
        Finally

            'COMオブジェクト解放処理
            Call MSubReleaseComObject(xlshsSheets)
            xlshsSheets = Nothing
            Call MSubReleaseComObject(xlwshTarget)
            xlwshTarget = Nothing
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' Excelクローズ処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MINtCloseExcel() As Integer

        Try
            '念のため存在確認
            If Not (XlappExcelControl_ExcelApplication Is Nothing) Then
                'Excelを終了する
                Call XlappExcelControl_ExcelApplication.Quit()
            End If
        Catch ex As Exception

            Throw
        Finally

            'COMオブジェクト解放処理
            Call MSubReleaseComObject(XlwbkExcelControl_ExcelWorkBook)
            XlwbkExcelControl_ExcelWorkBook = Nothing
            Call MSubReleaseComObject(XlwbksExcelControl_ExcelWorkBooks)
            XlwbksExcelControl_ExcelWorkBooks = Nothing
            Call MSubReleaseComObject(XlappExcelControl_ExcelApplication)
            XlappExcelControl_ExcelApplication = Nothing
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' Excel作成処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MINtMakeExcel() As Integer

        Dim intReturn As Integer
        Dim strSheetName As String

        Try
            '差分レコード(前)
            strSheetName = StrExcelControl_TableName & csStrExcelControl_AddSheetName_Before
            intReturn = MIntMakeSheet(strSheetName, DttExcelControl_BeforeDiffRecord)
            If intReturn <> csINTFunction_Ok Then
                '異常終了
                Return csINTFunction_Error
            End If

            '差分レコード(後)
            strSheetName = StrExcelControl_TableName & csStrExcelControl_AddSheetName_After
            intReturn = MIntMakeSheet(strSheetName, DttExcelControl_AfterDiffRecord)
            If intReturn <> csINTFunction_Ok Then
                '異常終了
                Return csINTFunction_Error
            End If

            '##S TRMC-9999-999 2025/11/07 ctc畔柳（Man・Go！対応）
            'SQL文出力（後）
            strSheetName = StrExcelControl_TableName & csStrExcelControl_AddSheetName_Sql
            intReturn = MIntMakeSqlSheet(strSheetName, DttExcelControl_AfterDiffRecord)
            If intReturn <> csINTFunction_Ok Then
                '異常終了
                Return csINTFunction_Error
            End If
            '##E TRMC-9999-999

            '不要シート確認
            intReturn = MIntDeleteDefaultSheet()

        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' シート作成処理
    ''' </summary>
    ''' <param name="pmvstrSheetName">シート名</param>
    ''' <param name="pmvdttTarget">対象データテーブル</param>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntMakeSheet(
                        ByVal pmvstrSheetName As String,
                        ByVal pmvdttTarget As DataTable
                            ) As Integer

        Dim intReturn As Integer
        Dim xlshsSheets As Excel.Sheets = Nothing
        Dim xlwshTarget As Excel.Worksheet = Nothing

        Try
            xlshsSheets = XlappExcelControl_ExcelApplication.Worksheets

            '既存の同名ワークシートは削除する
            For Each xlwshTarget In xlshsSheets
                With xlwshTarget
                    'シート名確認
                    If .Name = pmvstrSheetName Then
                        '一致する場合

                        'シートを削除
                        Call .Delete()
                        'ループ終了
                        Exit For
                    End If
                End With
            Next

            'ワークシート追加
            xlwshTarget = CType(xlshsSheets.Add(), Excel.Worksheet)
            'シート名設定
            xlwshTarget.Name = pmvstrSheetName

            'シート値設定処理
            intReturn = MIntSetSheetValues(xlwshTarget, pmvdttTarget)
        Catch ex As Exception

            Throw
        Finally

            'COMオブジェクト解放処理
            Call MSubReleaseComObject(xlshsSheets)
            xlshsSheets = Nothing
            Call MSubReleaseComObject(xlwshTarget)
            xlwshTarget = Nothing
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' SQLシート作成処理
    ''' </summary>
    ''' <param name="pmvstrSheetName">シート名</param>
    ''' <param name="pmvdttTarget">対象データテーブル</param>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntMakeSqlSheet(
                        ByVal pmvstrSheetName As String,
                        ByVal pmvdttTarget As DataTable
                            ) As Integer

        Dim intReturn As Integer
        Dim xlshsSheets As Excel.Sheets = Nothing
        Dim xlwshTarget As Excel.Worksheet = Nothing

        Try
            xlshsSheets = XlappExcelControl_ExcelApplication.Worksheets

            '既存の同名ワークシートは削除する
            For Each xlwshTarget In xlshsSheets
                With xlwshTarget
                    'シート名確認
                    If .Name = pmvstrSheetName Then
                        '一致する場合

                        'シートを削除
                        Call .Delete()
                        'ループ終了
                        Exit For
                    End If
                End With
            Next

            'ワークシート追加
            xlwshTarget = CType(xlshsSheets.Add(), Excel.Worksheet)
            'シート名設定
            xlwshTarget.Name = pmvstrSheetName

            'シート値設定処理
            intReturn = MIntSetSqlSentence(xlwshTarget, pmvdttTarget)
        Catch ex As Exception

            Throw
        Finally

            'COMオブジェクト解放処理
            Call MSubReleaseComObject(xlshsSheets)
            xlshsSheets = Nothing
            Call MSubReleaseComObject(xlwshTarget)
            xlwshTarget = Nothing
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function


    ''' <summary>
    ''' シート値設定処理
    ''' </summary>
    ''' <param name="pmvxlwshTarget">対象ワークシート</param>
    ''' <param name="pmvdttTarget">対象データテーブル</param>
    ''' <returns>正常終了=csINTFunction_Ok、レコードなし=csINTFunction_NoRecord、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntSetSheetValues(
                        ByVal pmvxlwshTarget As Excel.Worksheet,
                        ByVal pmvdttTarget As DataTable
                            ) As Integer

        'データテーブル確認
        If Not (pmvdttTarget Is Nothing) Then
            '存在する場合

            With pmvdttTarget
                'データ取得
                Dim intRowCount As Integer = .Rows.Count - 1
                Dim intRowIndex As Integer
                Dim intColCount As Integer = .Columns.Count - 2
                Dim intColIndex As Integer

                Dim intXlRowIndex As Integer
                Dim intXlColIndex As Integer

                Const csintHeaderCount = 1

                Dim strValues(intRowCount + csintHeaderCount, intColCount) As String

                'データテーブルから文字列配列を作成
                ''ヘッダ
                intRowIndex = 0
                For intColIndex = 0 To intColCount
                    'カラム名を取得
                    strValues(intRowIndex, intColIndex) = .Columns(intColIndex).ColumnName
                Next intColIndex
                ''レコード
                For intRowIndex = 0 To intRowCount
                    For intColIndex = 0 To intColCount
                        '値を取得
                        strValues(intRowIndex + csintHeaderCount, intColIndex) = .Rows(intRowIndex)(intColIndex).ToString
                    Next intColIndex
                Next intRowIndex

                'データ設定
                Dim xlrngStart As Excel.Range = Nothing
                Dim xlrngEnd As Excel.Range = Nothing
                Dim xlrngTarget As Excel.Range = Nothing

                Dim xlbrdsBorders As Excel.Borders
                Dim strColumnName As String
                Dim strValue As String

                Try
                    'セルを取得
                    ''開始セル
                    intXlRowIndex = 1
                    intXlColIndex = 1
                    xlrngStart = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                    ''終了セル
                    intXlRowIndex = intRowCount + 1 + csintHeaderCount
                    intXlColIndex = intColCount + 1
                    xlrngEnd = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                    ''対象セル
                    xlrngTarget = pmvxlwshTarget.Range(xlrngStart, xlrngEnd)

                    '値をまとめて貼り付け
                    xlrngTarget.Value = strValues

                    '罫線
                    xlbrdsBorders = xlrngTarget.Borders
                    xlbrdsBorders.Color = CLlBorderColor_Default
                    xlbrdsBorders.LineStyle = Excel.XlLineStyle.xlContinuous
                    xlbrdsBorders.Weight = Excel.XlBorderWeight.xlThin

                    'ヘッダー

                    '基本色
                    '開始セル
                    intXlRowIndex = 1
                    intXlColIndex = 1
                    xlrngStart = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                    '終了セル
                    intXlRowIndex = 1
                    intXlColIndex = intColCount + 1
                    xlrngEnd = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                    '対象セル
                    xlrngTarget = pmvxlwshTarget.Range(xlrngStart, xlrngEnd)
                    '基本色へ変更
                    xlrngTarget.Interior.Color = CLlHeaderColor_Default

                    '列
                    For intColIndex = 0 To intColCount
                        strColumnName = .Columns(intColIndex).ColumnName

                        '主キーが存在する場合
                        If Not (DicExcelControl_PrimaryKey Is Nothing) Then
                            '列名が主キーに含まれる場合
                            If DicExcelControl_PrimaryKey.ContainsKey(strColumnName) = True Then
                                '対象セル
                                intXlRowIndex = 1
                                intXlColIndex = intColIndex + 1
                                xlrngTarget = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                                '主キー色へ変更
                                xlrngTarget.Interior.Color = CLlHeaderColor_PrimaryKey
                            End If
                        End If

                        '差分列リストが存在する場合
                        If Not (LstExcelControl_DifferenceColumn Is Nothing) Then
                            '列名が差分列リストに含まれる場合
                            If LstExcelControl_DifferenceColumn.Contains(strColumnName) = True Then
                                '対象セル
                                intXlRowIndex = 1
                                intXlColIndex = intColIndex + 1
                                xlrngTarget = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                                '差分列色へ変更
                                xlrngTarget.Interior.Color = CLlHeaderColor_DifferenceColumn
                            End If
                        End If
                    Next intColIndex

                    'レコード
                    Dim intRatio As Integer = 50
                    Dim intCoefficient As Integer
                    '係数設定
                    If (intRowCount + 1) < intRatio Then
                        '行数が割合より小さい場合
                        intCoefficient = CInt(intRatio / (intRowCount + 1))
                    Else
                        '上記以外
                        intCoefficient = 1
                    End If

                    '差分行を1行ずつ読み込む
                    For intRowIndex = 0 To intRowCount

                        'プログレスバー(前：50%、後：50%、合計：100%)
                        If (intRowCount + 1) < intRatio Then
                            '差分が50件未満の場合
                            'プログレスバー値設定処理
                            Call MSubSetValueProgressBar(intCoefficient)
                        ElseIf intRowIndex Mod CInt((intRowCount + 1) / intRatio) = 0 Then
                            '読込行数が2%(50分の1)毎の場合
                            'プログレスバー値設定処理
                            Call MSubSetValueProgressBar(intCoefficient)
                        End If

                        '背景色

                        '開始セル
                        intXlRowIndex = intRowIndex + 1 + csintHeaderCount
                        intXlColIndex = 1
                        xlrngStart = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                        '終了セル
                        intXlRowIndex = intRowIndex + 1 + csintHeaderCount
                        intXlColIndex = intColCount + 1
                        xlrngEnd = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                        '対象セル
                        xlrngTarget = pmvxlwshTarget.Range(xlrngStart, xlrngEnd)

                        '差分ステータス確認
                        strValue = .Rows(intRowIndex)(csSTRFieldName_DifferenceStatus).ToString
                        '1文字目確認
                        If Mid(strValue, 1, 1) = "9" Then
                            'Nothingの場合

                            '相手無し色へ変更
                            xlrngTarget.Interior.Color = CLlBackColor_Nothing
                        Else
                            'Differenceの場合

                            '差分あり色へ変更
                            xlrngTarget.Interior.Color = CLlBackColor_Difference

                            '文字色
                            For intColIndex = 0 To intColCount
                                '文字確認
                                If Mid(strValue, intColIndex + 1, 1) = "1" Then
                                    '対象セル
                                    intXlRowIndex = intRowIndex + 1 + csintHeaderCount
                                    intXlColIndex = intColIndex + 1
                                    xlrngTarget = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                                    '差分あり色へ変更
                                    xlrngTarget.Font.Color = CLlForeColor_Difference
                                    '太文字へ変更
                                    xlrngTarget.Font.Bold = True
                                End If
                            Next intColIndex
                        End If
                    Next intRowIndex

                Catch ex As Exception

                    Throw
                Finally

                    'COMオブジェクト解放処理
                    Call MSubReleaseComObject(xlrngStart)
                    Call MSubReleaseComObject(xlrngEnd)
                    Call MSubReleaseComObject(xlrngTarget)
                End Try

            End With

            '正常終了
            Return csINTFunction_Ok
        Else
            '上記以外

            'レコードなし
            Return csINTFunction_NoRecord
        End If

    End Function

    ''' <summary>
    ''' シート値設定処理
    ''' </summary>
    ''' <param name="pmvxlwshTarget">対象ワークシート</param>
    ''' <param name="pmvdttTarget">対象データテーブル</param>
    ''' <returns>正常終了=csINTFunction_Ok、レコードなし=csINTFunction_NoRecord、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntSetSqlSentence(
                        ByVal pmvxlwshTarget As Excel.Worksheet,
                        ByVal pmvdttTarget As DataTable
                            ) As Integer

        'データテーブル確認
        If Not (pmvdttTarget Is Nothing) Then
            '存在する場合

            With pmvdttTarget

                '配列用
                Dim intRowCount As Integer = .Rows.Count
                Dim intColCount As Integer = .Columns.Count
                Dim intRowIndex As Integer = 0
                Dim intColIndex As Integer = 0
                Dim strValues(intRowCount - 1, 0) As String

                'Excelセル用
                Dim intXlRowIndex As Integer
                Dim intXlColIndex As Integer
                Dim xlrngStart As Excel.Range = Nothing
                Dim xlrngEnd As Excel.Range = Nothing
                Dim xlrngTarget As Excel.Range = Nothing
                Dim xlbrdsBorders As Excel.Borders

                'SQL組み立て用
                Dim csSTRInsertSql As String = "INSERT INTO @TABLENAME VALUES (@PARAMETER);"
                Dim csSTRUpdateSql As String = "UPDATE @TABLENAME (@COLUMNS) VALUES (@PARAMETER) WHERE ID = '@ID';"
                Dim strSql As String = ""
                Dim strColumns As String = ""
                Dim strParameter As String = ""
                Dim strDifferenceStatus As String
                Dim strValue As String = ""


                Try
                    'SQL文作成
                    For Each dtRow As DataRow In .Rows

                        '差分ステータス確認
                        strDifferenceStatus = dtRow(csSTRFieldName_DifferenceStatus).ToString

                        '1文字目確認
                        If Mid(strDifferenceStatus, 1, 1) = csSTRDifferenceStatus_Nothing Then
                            'Nothingの場合　→　Insert文

                            strParameter = ""
                            For Each dtCol As DataColumn In .Columns
                                '対象テーブルのフィールド型を出力するやつ
                                'strTypeName = .Columns(dtCol.ColumnName).DataType.FullName
                                'Debug.WriteLine(dtCol.ColumnName & "||" & strTypeName)

                                If (dtCol.ColumnName = csSTRFieldName_Id) OrElse (dtCol.ColumnName = csSTRFieldName_DifferenceStatus) Then
                                    'ID列は自動生成のため、Insertの対象外とする
                                    Continue For
                                End If

                                'フォーマット
                                Dim objValue As Object
                                objValue = dtRow(dtCol)
                                strValue = MSTrFormatValue(objValue)

                                'Debug.WriteLine(dtCol.ColumnName & "||" & strValue)

                                'パラメータ組み立て
                                If strParameter = "" Then
                                    strParameter = strValue
                                Else
                                    strParameter = strParameter & "," & strValue
                                End If
                            Next

                            'SQL文組み立て
                            strSql = csSTRInsertSql
                            strSql = strSql.Replace("@TABLENAME", StrExcelControl_TableName)
                            strSql = strSql.Replace("@PARAMETER", strParameter)

                            strValues(intRowIndex, 0) = strSql

                            intRowIndex = intRowIndex + 1
                        Else
                            'Differenceの場合　→　Update文

                            strColumns = ""
                            strParameter = ""

                            For intColIndex = 0 To intColCount - 1
                                If (.Columns(intColIndex).ColumnName = csSTRFieldName_Id) OrElse (.Columns(intColIndex).ColumnName = csSTRFieldName_DifferenceStatus) Then
                                    'ID列は自動生成のため、Updateの対象外とする
                                    Continue For
                                ElseIf Mid(strDifferenceStatus, intColIndex + 1, 1) = csSTRDifferenceStatus_Match Then
                                    '一致しているフィールドはUpdateの対象外とする
                                    Continue For
                                End If

                                'フォーマット
                                Dim objValue As Object
                                objValue = dtRow(intColIndex)
                                strValue = MSTrFormatValue(objValue)


                                '列名組み立て
                                If strColumns = "" Then
                                    strColumns = .Columns(intColIndex).ColumnName
                                Else
                                    strColumns = strColumns & "," & .Columns(intColIndex).ColumnName
                                End If

                                'パラメータ組み立て
                                If strParameter = "" Then
                                    strParameter = strValue
                                Else
                                    strParameter = strParameter & "," & strValue
                                End If
                            Next


                            'SQL文組み立て
                            strSql = csSTRUpdateSql
                            strSql = strSql.Replace("@TABLENAME", StrExcelControl_TableName)
                            strSql = strSql.Replace("@COLUMNS", strColumns)
                            strSql = strSql.Replace("@PARAMETER", strParameter)
                            strSql = strSql.Replace("@ID", dtRow(csSTRFieldName_Id))

                            strValues(intRowIndex, 0) = strSql

                            intRowIndex = intRowIndex + 1
                        End If
                    Next


                    'セルを取得
                    ''開始セル
                    intXlRowIndex = 1
                    intXlColIndex = 1
                    xlrngStart = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                    ''終了セル
                    intXlRowIndex = intRowIndex
                    intXlColIndex = 1
                    xlrngEnd = CType(pmvxlwshTarget.Cells(intXlRowIndex, intXlColIndex), Excel.Range)
                    ''対象セル
                    xlrngTarget = pmvxlwshTarget.Range(xlrngStart, xlrngEnd)

                    '値をまとめて貼り付け
                    xlrngTarget.Value = strValues

                    ''罫線
                    'xlbrdsBorders = xlrngTarget.Borders
                    'xlbrdsBorders.Color = CLlBorderColor_Default
                    'xlbrdsBorders.LineStyle = Excel.XlLineStyle.xlContinuous
                    'xlbrdsBorders.Weight = Excel.XlBorderWeight.xlThin

                Catch ex As Exception

                    Throw
                Finally

                    'COMオブジェクト解放処理
                    Call MSubReleaseComObject(xlrngStart)
                    Call MSubReleaseComObject(xlrngEnd)
                    Call MSubReleaseComObject(xlrngTarget)
                End Try

            End With

            '正常終了
            Return csINTFunction_Ok
        Else
            '上記以外

            'レコードなし
            Return csINTFunction_NoRecord
        End If

    End Function

    ''' <summary>
    ''' SQLパラメータ用フォーマット処理
    ''' </summary>
    ''' <param name="pmvobjValue">対象フィールド値</param>
    ''' <returns>SQL文用パラメータ(String or Integer)</returns>
    ''' <remarks></remarks>
    Private Function MSTrFormatValue(ByVal pmvobjValue As Object) As String

        Try
            If pmvobjValue Is DBNull.Value Then
                Return "NULL"
            Else
                Select Case pmvobjValue.GetType.FullName
                    Case "System.String"
                        Return "'" & MSTrEscapeValue(pmvobjValue.ToString) & "'"
                    Case "System.Int16", "System.Int32", "System.Int64"
                        Return pmvobjValue
                    Case "System.Boolean"
                        Return pmvobjValue
                    Case "System.DateTime"
                        Return "'" & MSTrEscapeValue(pmvobjValue.ToString) & "'"
                    Case Else
                        Return "'" & MSTrEscapeValue(pmvobjValue.ToString) & "'"
                End Select
            End If
        Catch ex As Exception
            Return "Error"
        End Try

    End Function


    ''' <summary>
    ''' SQLパラメータ用エスケープ処理
    ''' </summary>
    ''' <param name="pmvstrValue">対象フィールド値</param>
    ''' <returns>SQL文用パラメータ(String)</returns>
    ''' <remarks></remarks>
    Private Function MSTrEscapeValue(ByVal pmvstrValue As String) As String
        Dim value As String = pmvstrValue

        Try
            value = value.Replace("'", "''")
            value = value.Replace("""", """""")
        Catch ex As Exception

            '何か書きます　畔柳
            Return value
        End Try

        Return value

    End Function


    ''' <summary>
    ''' デフォルトシート削除処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntDeleteDefaultSheet() As Integer

        Dim xlwshTarget As Excel.Worksheet = Nothing

        Try
            '末尾のワークシートを取得
            With XlwbkExcelControl_ExcelWorkBook.Worksheets
                xlwshTarget = CType(.Item(.Count), Excel.Worksheet)
            End With
            With xlwshTarget
                'シート名がデフォルト名と等しい場合
                If .Name = csStrExcelControl_SheetName_Default Then
                    'シート削除
                    Call .Delete()
                End If
            End With
        Catch ex As Exception

            Throw
        Finally

            'COMオブジェクト解放処理
            Call MSubReleaseComObject(xlwshTarget)
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' COMオブジェクト解放処理
    ''' </summary>
    ''' <param name="pmvobjComObject">COMオブジェクト</param>
    ''' <remarks></remarks>
    Private Sub MSubReleaseComObject(ByVal pmvobjComObject As Object)
        '存在確認
        If Not (pmvobjComObject Is Nothing) Then
            'COMオブジェクトの参照カウントを解放する
            Call System.Runtime.InteropServices.Marshal.ReleaseComObject(pmvobjComObject)
        End If
    End Sub

    ''' <summary>
    ''' プログレスバー値設定処理
    ''' </summary>
    ''' <param name="pmvintAddValue">加算値</param>
    ''' <remarks></remarks>
    Private Sub MSubSetValueProgressBar(ByVal pmvintAddValue As Integer)
        Dim intRatio As Integer = 50
        Dim intMax As Integer = 100

        With PrbExcelControl_ProgressBar
            '値確認
            If .Value < intRatio AndAlso intRatio <= (.Value + pmvintAddValue) Then
                '値が50未満、かつ、値＋係数が50以上の場合
                '値を50に設定
                .Value = intRatio
                '##S 20250402 ctc)堤(機能修正:100%丁度で出力エラー)
                'ElseIf .Value < intMax AndAlso intMax <= (.Value + pmvintAddValue) Then
            ElseIf .Value <= intMax AndAlso intMax <= (.Value + pmvintAddValue) Then
                '##S 20250402
                '値が100未満、かつ、値＋係数が100以上の場合
                '値を100に設定
                .Value = intMax
            Else
                '上記以外
                'カウントアップ
                .Value += pmvintAddValue
            End If
        End With
    End Sub
#End Region
End Class
