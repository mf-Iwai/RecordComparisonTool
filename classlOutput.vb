Imports System.IO
Imports System.Reflection.Assembly

''' <summary>
''' 出力クラス
''' </summary>
''' <remarks></remarks>
Public Class classlOutput
#Region "宣言"
    ''' <summary>
    ''' データコントロールクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllOutput_DataControl As classlDataControl
    ''' <summary>
    ''' Excelコントロールクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllOutput_ExcelControl As classlExcelControl
    ''' <summary>
    ''' CSVコントロールクラス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllOutput_CsvControl As classlCsvControl
    ''' <summary>
    ''' マスタ名
    ''' </summary>
    ''' <remarks></remarks>
    Private StrOutput_MasterName As String
    ''' <summary>
    ''' 起動時刻
    ''' </summary>
    ''' <remarks></remarks>
    Private StrOutput_ControlStartupTime As String
    ''' <summary>
    ''' 更新日時
    ''' </summary>
    ''' <remarks></remarks>
    Private DatOutput_UpdateDate As Date
    ''' <summary>
    ''' 有効期限
    ''' </summary>
    ''' <remarks></remarks>
    Private StrOutput_ExpirationDate As String
    ''' <summary>
    ''' 差分レコード(前)
    ''' </summary>
    ''' <remarks></remarks>
    Private DttOutput_BeforeDiffRecord As DataTable
    ''' <summary>
    ''' 差分レコード(後)
    ''' </summary>
    ''' <remarks></remarks>
    Private DttOutput_AfterDiffRecord As DataTable
    ''' <summary>
    ''' CSV更新日時
    ''' </summary>
    ''' <remarks></remarks>
    Private DatOutput_Csv_UpdateDate As Date

    '出力フォルダ　フルパス
    Private StrOutput_OutputFolderFullPath As String
    '差分Excel　フルパス
    Private StrOutput_DiffExcelFullPath As String
    '証明書CSV　フルパス
    Private StrOutput_CertificateCsvFullPath As String

    Private Const csStrOutput_AddName_OutputFolder As String = "_出力"
    Private Const csStrOutput_AddName_DiffExcel As String = "_結果出力.xlsx"
    Private Const csStrOutput_AddName_CertificateCsv As String = "_証明出力.csv"
#End Region

#Region "コンストラクター"
    ''' <summary>
    ''' 新規オブジェクト インスタンスを作成します。
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New(ByVal pmvcllControl As classlControl)
        'データコントロールクラス
        CllOutput_DataControl = New classlDataControl
        'Excelコントロールクラス
        CllOutput_ExcelControl = New classlExcelControl
        'Excelコントロールクラス
        CllOutput_CsvControl = New classlCsvControl

        With pmvcllControl
            'マスタ名
            StrOutput_MasterName = .PSTrSchemaName
            '起動時刻
            StrOutput_ControlStartupTime = .PDAtStartupTime.ToString("yyyyMMdd_HHmm")
            '更新日時
            DatOutput_UpdateDate = .PDAtAfterUpdateDate
        End With

        '差分レコード(前)
        DttOutput_BeforeDiffRecord = New DataTable
        '差分レコード(後)
        DttOutput_AfterDiffRecord = New DataTable

        '出力フォルダ　フルパス
        StrOutput_OutputFolderFullPath = Path.Combine(Path.GetDirectoryName(GetExecutingAssembly.Location), StrOutput_ControlStartupTime & csStrOutput_AddName_OutputFolder)
        '差分Excel　フルパス
        StrOutput_DiffExcelFullPath = Path.Combine(StrOutput_OutputFolderFullPath, StrOutput_ControlStartupTime & "_" & StrOutput_MasterName & csStrOutput_AddName_DiffExcel)
        '証明書CSV　フルパス
        StrOutput_CertificateCsvFullPath = Path.Combine(StrOutput_OutputFolderFullPath, StrOutput_ControlStartupTime & csStrOutput_AddName_CertificateCsv)

        'CSV更新日時
        DatOutput_Csv_UpdateDate = File.GetLastWriteTime(StrOutput_CertificateCsvFullPath)
    End Sub

    ''' <summary>
    ''' インスタンスを解放します。
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub Finalize()
        'データコントロールクラス
        CllOutput_DataControl = Nothing
        'Excelコントロールクラス
        'CllOutput_ExcelControl = Nothing
        'Csvコントロールクラス
        CllOutput_CsvControl = Nothing

        'マスタ名
        StrOutput_MasterName = Nothing
        '起動時刻
        StrOutput_ControlStartupTime = Nothing
        '更新日時
        DatOutput_UpdateDate = Nothing

        '差分レコード(前)
        DttOutput_BeforeDiffRecord = Nothing
        '差分レコード(後)
        DttOutput_AfterDiffRecord = Nothing

        MyBase.Finalize()
    End Sub
#End Region

#Region "プロパティ"
    ''' <summary>
    ''' プログレスバー
    ''' (そのままExcel、CSVコントロールクラスへ渡す)
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PPRbProgressBarToExcelControl() As ProgressBar
        Set(ByVal value As ProgressBar)
            'Excel
            CllOutput_ExcelControl.PPRbProgressBar = value
            'CSV
            CllOutput_CsvControl.PPRbProgressBar = value
        End Set
    End Property
#End Region

#Region "メソッド"
    ''' <summary>
    ''' 差分結果Excel出力処理
    ''' </summary>
    ''' <param name="pmvcllDataControl">データコントロール</param>
    ''' <returns>正常終了=csINTFunction_Ok、処理済み=csINTFunction_End、レコードなし=csINTFunction_NoRecord、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Public Function MINtOutputDiffResultExcel(ByVal pmvcllDataControl As classlDataControl) As Integer

        Dim intReturn As Integer

        Try
            '引数を退避
            CllOutput_DataControl = pmvcllDataControl

            'データテーブル設定処理
            intReturn = MIntSetDataTable()
            '結果確認
            If intReturn = csINTFunction_NoRecord Then
                'レコードなし
                Return csINTFunction_NoRecord
            End If

            'Excelプロパティ設定処理
            Call MSubSetExcelProperty()

            'フォルダ存在確認処理
            intReturn = MINtCreateFolder(StrOutput_OutputFolderFullPath)

            'Excel出力処理
            intReturn = CllOutput_ExcelControl.MINtOutputExcel()
            '結果確認
            If intReturn = csINTFunction_End Then
                '処理済み
                Return csINTFunction_End
            End If
        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' データテーブル設定処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、レコードなし=csINTFunction_NoRecord、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntSetDataTable() As Integer

        Dim intReturnBefore As Integer
        Dim intReturnAfter As Integer
        Dim dttBefore As DataTable = Nothing
        Dim dttAfter As DataTable = Nothing

        Try
            With CllOutput_DataControl
                'テーブル(前)
                intReturnBefore = MIntGetDiffDataTable(.PDGvBeforeRecord, dttBefore)
                'テーブル(後)
                intReturnAfter = MIntGetDiffDataTable(.PDGvAfterRecord, dttAfter)
            End With

            '結果確認
            If intReturnBefore = csINTFunction_NoRecord _
            AndAlso intReturnAfter = csINTFunction_NoRecord Then
                'レコードなし
                Return csINTFunction_NoRecord
            End If

            '取得したデータテーブルを設定
            DttOutput_BeforeDiffRecord = dttBefore
            DttOutput_AfterDiffRecord = dttAfter
        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' 差分データテーブル取得処理
    ''' </summary>
    ''' <param name="pmvdgvTarget">対象データグリッドビュー</param>
    ''' <param name="pmrdttDiffData">差分データテーブル</param>
    ''' <returns>正常終了=csINTFunction_Ok、レコードなし=csINTFunction_NoRecord、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntGetDiffDataTable(
                        ByVal pmvdgvTarget As DataGridView,
                        ByRef pmrdttDiffData As DataTable
                            ) As Integer

        Dim dttTarget As DataTable = CType(pmvdgvTarget.DataSource, DataTable)
        Dim strFilter As String = csSTRFieldName_DifferenceStatus & " <> ''"

        Try
            '取得したデータテーブルが空
            If dttTarget Is Nothing Then
                'データなし
                Return csINTFunction_NoRecord
            End If

            'データテーブル確認
            With dttTarget
                'レコード0件、または、差分ステータス列が存在しない場合
                If .Rows.Count = 0 _
                OrElse .Columns.Contains(csSTRFieldName_DifferenceStatus) = False Then
                    'データなし
                    Return csINTFunction_NoRecord
                End If
            End With

            '差分ステータス列の確認
            With dttTarget.Select(strFilter)
                '対象レコードが0件
                If .Count = 0 Then
                    'データなし
                    Return csINTFunction_NoRecord
                End If

                '対象データ取得
                pmrdttDiffData = .CopyToDataTable
            End With
        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' Excelプロパティ設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetExcelProperty()
        With CllOutput_ExcelControl
            'Excelフルパス
            .PSTrExcelFullPath = StrOutput_DiffExcelFullPath
            'テーブル名
            .PSTrTableName = CllOutput_DataControl.PSTrTableName
            '差分レコード(前)
            .PDTtBeforeDiffRecord = DttOutput_BeforeDiffRecord
            '差分レコード(後)
            .PDTtAfterDiffRecord = DttOutput_AfterDiffRecord
            '主キー
            .PDIcPrimaryKey = CllOutput_DataControl.PDIcPrimaryKeyInfo
            'テーブル一覧（前）
            .PDIcBeforeTableList = CllOutput_DataControl.PDIcBeforeTableList
            'テーブル一覧（後）
            .PDIcAfterTableList = CllOutput_DataControl.PDIcAfterTableList
            '差分列リスト
            .PLStDifferenceColumn = CllOutput_DataControl.PLStDifferenceColumn
        End With
    End Sub

    ''' <summary>
    ''' 証明書出力処理
    ''' </summary>
    ''' <param name="pmovstrExpirationDate">有効期限</param>
    ''' <returns>正常終了=csINTFunction_Ok、処理済み=csINTFunction_End、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Public Function MINtOutputCertificateCsv(Optional ByVal pmovstrExpirationDate As String = vbNullString) As Integer

        Dim intReturn As Integer

        Try
            '有効期限
            StrOutput_ExpirationDate = pmovstrExpirationDate

            'CSVプロパティ設定処理
            Call MSubSetCsvProperty()

            With CllOutput_CsvControl
                If pmovstrExpirationDate = vbNullString Then
                    '有効期限なしの場合

                    'フォルダ存在確認処理
                    intReturn = MINtCreateFolder(StrOutput_OutputFolderFullPath)

                    'CSV出力処理
                    intReturn = .MINtOutputCsv()
                    '結果確認
                    If intReturn = csINTFunction_End Then
                        '処理済み
                        Return csINTFunction_End
                    End If

                Else
                    '上記以外

                    'CSV有効期限書き込み処理
                    intReturn = .MINtWriteExpirationDate()

                End If
            End With

        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' CSVプロパティ設定処理
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSetCsvProperty()
        With CllOutput_CsvControl
            'CSVフルパス
            .PSTrCsvFullPath = StrOutput_CertificateCsvFullPath
            'マスタ名
            .PSTrSchemaName = StrOutput_MasterName
            '更新日時
            .PDAtUpdateDate = DatOutput_UpdateDate
            '有効期限
            .PDAtExpirationDate = StrOutput_ExpirationDate
            'CSV更新日時
            .PDAtCsvUpdateDate = DatOutput_Csv_UpdateDate
        End With
    End Sub
#End Region
End Class
