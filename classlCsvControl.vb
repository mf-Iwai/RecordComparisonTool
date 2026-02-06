Imports System.IO
Imports System.Text
Imports Microsoft.VisualBasic.FileIO

''' <summary>
''' CSVコントロールクラス
''' </summary>
''' <remarks></remarks>
Public Class classlCsvControl
#Region "宣言"
    ''' <summary>
    ''' CSVフルパス
    ''' </summary>
    ''' <remarks></remarks>
    Private StrCsvControl_CsvFullPath As String
    ''' <summary>
    ''' マスタ名
    ''' </summary>
    ''' <remarks></remarks>
    Private StrCsvControl_MasterName As String
    ''' <summary>
    ''' 更新日時
    ''' </summary>
    ''' <remarks></remarks>
    Private DatCsvControl_UpdateDate As Date
    ''' <summary>
    ''' 有効期限
    ''' </summary>
    ''' <remarks></remarks>
    Private StrCsvControl_ExpirationDate As String
    ''' <summary>
    ''' 更新日時
    ''' </summary>
    ''' <remarks></remarks>
    Private DatCsvControl_Csv_UpdateDate As Date
    ''' <summary>
    ''' プログレスバー
    ''' </summary>
    ''' <remarks></remarks>
    Private PrbCsvControl_ProgressBar As ProgressBar

    '完了ファイル名ディクショナリ
    Private DicCsvControl_CompletionFileName As Dictionary(Of Integer, String)

#Region "CSV"
    ''' <summary>
    ''' ストリームライター
    ''' </summary>
    ''' <remarks></remarks>
    Private SwrCsvControl_File As StreamWriter
#End Region

#Region "定数"
    'マスタ名
    Private Const csStrCsvControl_Index_MasterName As String = "01"
    '更新日時
    Private Const csStrCsvControl_Index_UpdateDate As String = "02"
    '有効期限
    Private Const csStrCsvControl_Index_ExpirationDate As String = "99"
#End Region

#End Region

#Region "コンストラクター"
    ''' <summary>
    ''' 新規オブジェクト インスタンスを作成します。
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        '完了ファイル名ディクショナリ
        DicCsvControl_CompletionFileName = New Dictionary(Of Integer, String)
    End Sub

    ''' <summary>
    ''' インスタンスを解放します。
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub Finalize()
        'ストリームライター
        SwrCsvControl_File = Nothing
        '完了ファイル名ディクショナリ
        DicCsvControl_CompletionFileName = Nothing

        MyBase.Finalize()
    End Sub
#End Region

#Region "プロパティ"
    ''' <summary>
    ''' CSVフルパス
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PSTrCsvFullPath() As String
        Set(ByVal value As String)
            StrCsvControl_CsvFullPath = value
        End Set
    End Property
    ''' <summary>
    ''' マスタ名
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PSTrSchemaName() As String
        Set(ByVal value As String)
            StrCsvControl_MasterName = value
        End Set
    End Property
    ''' <summary>
    ''' 更新日時
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PDAtUpdateDate() As Date
        Set(ByVal value As Date)
            DatCsvControl_UpdateDate = value
        End Set
    End Property
    ''' <summary>
    ''' 有効期限
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PDAtExpirationDate() As String
        Set(ByVal value As String)
            StrCsvControl_ExpirationDate = value
        End Set
    End Property
    ''' <summary>
    ''' CSV更新日時
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PDAtCsvUpdateDate() As Date
        Set(ByVal value As Date)
            DatCsvControl_Csv_UpdateDate = value
        End Set
    End Property
    ''' <summary>
    ''' プログレスバー
    ''' </summary>
    ''' <remarks></remarks>
    Public WriteOnly Property PPRbProgressBar() As ProgressBar
        Set(ByVal value As ProgressBar)
            PrbCsvControl_ProgressBar = value
        End Set
    End Property
#End Region

#Region "メソッド"
    ''' <summary>
    ''' CSV出力処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、処理済み=csINTFunction_End、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Public Function MINtOutputCsv() As Integer

        Dim intReturn As Integer

        Try
            With DicCsvControl_CompletionFileName
                '完了の場合
                If .ContainsValue(StrCsvControl_CsvFullPath) = True Then
                    '処理済み
                    Return csINTFunction_End
                End If

                'CSVオープン処理
                intReturn = MIntOpenCsv()
                '結果確認
                If intReturn = csINTFunction_Ok Then
                    '正常終了の場合

                    'CSV作成処理
                    intReturn = MIntMakeCsv()
                End If

                '完了ファイル名に追加
                Call .Add(.Count + 1, StrCsvControl_CsvFullPath)
            End With
        Catch ex As Exception

            Throw
        Finally

            'CSVクローズ処理
            intReturn = MIntCloseCsv()
        End Try

        'プログレスバー
        With PrbCsvControl_ProgressBar
            .Value = .Maximum
        End With

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' CSVオープン処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntOpenCsv() As Integer

        Dim blnAppendFlg As Boolean = True
        Dim encEncoding As Encoding = Encoding.GetEncoding(csSTrEncoding_ShiftJis)

        Try
            'CSV作成
            SwrCsvControl_File = New StreamWriter(StrCsvControl_CsvFullPath, blnAppendFlg, encEncoding)
        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' CSVクローズ処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntCloseCsv() As Integer

        Try
            '念のため存在確認
            If Not (SwrCsvControl_File Is Nothing) Then
                'ファイルを閉じる
                Call SwrCsvControl_File.Close()
                'クリア
                SwrCsvControl_File = Nothing
            End If
        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' CSV作成処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Private Function MIntMakeCsv() As Integer

        Dim dicTargetList As New Dictionary(Of String, String)
        Dim kvpTarget As KeyValuePair(Of String, String)
        Dim strKey As String
        Dim strValue As String
        Dim strOutput As String
        Dim intCoefficient As Integer

        Try
            '対象リスト作成
            With dicTargetList
                'マスタ名
                strKey = csStrCsvControl_Index_MasterName
                strValue = StrCsvControl_MasterName
                Call .Add(strKey, strValue)
                '更新日時
                strKey = csStrCsvControl_Index_UpdateDate
                strValue = Format(DatCsvControl_UpdateDate, csSTrFormat_Full_NumberOnly)
                Call .Add(strKey, strValue)
            End With

            '係数設定
            intCoefficient = CInt(100 / dicTargetList.Count)
            For Each kvpTarget In dicTargetList
                'プログレスバー
                With PrbCsvControl_ProgressBar
                    '最大以下の場合
                    If .Value + intCoefficient <= .Maximum Then
                        'カウントアップ
                        .Value += intCoefficient
                    End If
                End With

                '出力文字列作成
                With kvpTarget
                    strOutput = .Key & .Value
                End With
                '書き込み
                Call SwrCsvControl_File.WriteLine(strOutput)
            Next

        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' CSV有効期限書き込み処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok、例外発生=Exception</returns>
    ''' <remarks></remarks>
    Public Function MINtWriteExpirationDate() As Integer

        Dim blnExistsFlg As Boolean
        Dim datCsvUpdateDate As Date
        Dim intReturn As Integer
        Dim strOutput As String = vbNullString

        Try
            'ファイルの存在確認
            blnExistsFlg = File.Exists(StrCsvControl_CsvFullPath)
            '結果確認
            If blnExistsFlg = True Then
                'ファイルが存在する場合

                'CSV更新日時
                datCsvUpdateDate = File.GetLastWriteTime(StrCsvControl_CsvFullPath)
                '結果確認
                If datCsvUpdateDate > DatCsvControl_Csv_UpdateDate Then
                    '更新日時が新しい場合

                    'CSVオープン処理
                    intReturn = MIntOpenCsv()

                    '出力文字列作成
                    strOutput &= csStrCsvControl_Index_ExpirationDate
                    strOutput &= StrCsvControl_ExpirationDate

                    '書き込み
                    Call SwrCsvControl_File.WriteLine(strOutput)
                End If

            End If
        Catch ex As Exception

            Throw
        Finally

            'CSVクローズ処理
            intReturn = MIntCloseCsv()
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function
#End Region
End Class
