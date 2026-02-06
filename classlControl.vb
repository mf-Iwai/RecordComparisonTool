Imports System.IO
Imports InterSystems.Data.IRISClient

''' <summary>
''' コントロールクラス
''' </summary>
''' <remarks></remarks>
Public Class classlControl

#Region "宣言"
    '##S TRMC-9999-000 2025/08 ctc)畔柳（Man・Go！用カスタマイズ）
    'コネクションパネル（比較元）
    Private FrmConnectionPanel_Before As frmConnectionPanel

    'コネクションパネル（比較先）
    Private FrmConnectionPanel_After As frmConnectionPanel
    '##E TRMC-9999-000 

    ''' <summary>
    ''' メンテナンスモードフラグ
    ''' </summary>
    ''' <remarks></remarks>
    Private BlnControl_MaintenanceMode As Boolean

    ''' <summary>
    ''' スキーマ名
    ''' </summary>
    ''' <remarks></remarks>
    Private StrControl_SchemaName As String

    ''' <summary>
    ''' 比較対象テーブル
    ''' </summary>
    Private DicControl_TargetTableList As Dictionary(Of String, classlTableInfo)

    ''' <summary>
    ''' テーブルリスト(前)
    ''' </summary>
    ''' <remarks></remarks>
    Private DicControl_BeforeTableList As Dictionary(Of String, classlTableInfo)
    ''' <summary>
    ''' テーブルリスト(後)
    ''' </summary>
    ''' <remarks></remarks>
    Private DicControl_AfterTableList As Dictionary(Of String, classlTableInfo)


    ''' <summary>
    ''' 起動時刻
    ''' </summary>
    ''' <remarks></remarks>
    Private DatControl_StartupTime As Date
    ''' <summary>
    ''' 更新日時(後)
    ''' </summary>
    ''' <remarks></remarks>
    Private DatControl_AfterUpdateDate As Date

#End Region

#Region "コンストラクター"
    ''' <summary>
    ''' 新規オブジェクト インスタンスを作成します。
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub New()
        DicControl_BeforeTableList = New Dictionary(Of String, classlTableInfo)
        DicControl_AfterTableList = New Dictionary(Of String, classlTableInfo)
        DatControl_StartupTime = Now()
    End Sub

    ''' <summary>
    ''' インスタンスを解放します。
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub Finalize()
        DicControl_BeforeTableList = Nothing
        DicControl_AfterTableList = Nothing
        DatControl_StartupTime = Nothing

        MyBase.Finalize()
    End Sub
#End Region

#Region "プロパティ"
    '##S TRMC-9999-000 2025/08 ctc)畔柳（Man・Go！用カスタマイズ）
    'コネクションパネル（比較元）
    Public Property PFRmConnectionPanel_Before As frmConnectionPanel
        Get
            Return FrmConnectionPanel_Before
        End Get
        Set(value As frmConnectionPanel)
            FrmConnectionPanel_Before = value
        End Set
    End Property

    'コネクションパネル（比較先）
    Public Property PFRmConnectionPanel_After As frmConnectionPanel
        Get
            Return FrmConnectionPanel_After
        End Get
        Set(value As frmConnectionPanel)
            FrmConnectionPanel_After = value
        End Set
    End Property
    '##E TRMC-9999-000 

    '##S EMC-1012-047 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    ''' <summary>
    ''' メンテナンスモード
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PBLnMaintenanceMode As Boolean
        Get
            Return BlnControl_MaintenanceMode
        End Get
        Set(ByVal value As Boolean)
            BlnControl_MaintenanceMode = value
        End Set
    End Property
    ''' <summary>
    ''' スキーマ名
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PSTrSchemaName As String
        Get
            Return StrControl_SchemaName
        End Get
        Set(ByVal value As String)
            StrControl_SchemaName = value
        End Set
    End Property
    ''' <summary>
    ''' テーブルリスト(前)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDIcBeforeTableList As Dictionary(Of String, classlTableInfo)
        Get
            Return DicControl_BeforeTableList
        End Get
        Set(ByVal value As Dictionary(Of String, classlTableInfo))
            DicControl_BeforeTableList = value
        End Set
    End Property
    ''' <summary>
    ''' テーブルリスト(後)
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PDIcAfterTableList As Dictionary(Of String, classlTableInfo)
        Get
            Return DicControl_AfterTableList
        End Get
        Set(ByVal value As Dictionary(Of String, classlTableInfo))
            DicControl_AfterTableList = value
        End Set
    End Property
    ''' <summary>
    ''' 起動時刻
    ''' </summary>
    ''' <remarks></remarks>
    Public ReadOnly Property PDAtStartupTime() As Date
        Get
            Return DatControl_StartupTime
        End Get
    End Property
    ''' <summary>
    ''' 更新日時(後)
    ''' </summary>
    ''' <remarks></remarks>
    Public Property PDAtAfterUpdateDate() As Date
        Get
            Return DatControl_AfterUpdateDate
        End Get
        Set(ByVal value As Date)
            DatControl_AfterUpdateDate = value
        End Set
    End Property
#End Region

#Region "メソッド"
    ''' <summary>
    ''' オープン処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok</returns>
    ''' <remarks></remarks>
    Public Function MINtOpen() As Integer

        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' クローズ処理
    ''' </summary>
    ''' <returns>正常終了=csINTFunction_Ok</returns>
    ''' <remarks></remarks>
    Public Function MINtClose() As Integer

        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' テーブル情報取得
    ''' </summary>
    ''' <param name="pmrdicTableInfoList">テーブル情報リスト</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Public Function MINtGetTableList(ByRef pmrdicTableInfoList As Dictionary(Of String, String)) As Integer

        Dim intReturn As Integer = csINTFunction_Error
        Dim cllTableInfo As classlTableInfo
        Dim strTargetTable As String
        Dim lstTargetTables As New List(Of String)
        Dim dttTable_Before As DataTable
        Dim dttTable_After As DataTable

        Try
            '【比較元】
            With FrmConnectionPanel_Before
                If .PCLlIris IsNot Nothing Then
                    '比較テーブル
                    If .PSTrTargetTable = "*" Then
                        '////////////////////////////////////////////
                        '//
                        '// 全テーブル比較
                        '//
                        '////////////////////////////////////////////


                        'スキーマ内テーブルの取得
                        .PCLlIris.MIntGetSchemaTable(lstTargetTables, PSTrSchemaName)

                        For Each strTableName In lstTargetTables

                            'テーブル名にはスキーマ名が入っている場合一旦除外
                            If strTableName.IndexOf(".") >= 0 Then
                                strTableName = strTableName.Split("."c)(1)
                            End If

                            'スキーマ名＋テーブル名
                            strTargetTable = PSTrSchemaName & "." & strTableName

                            'テーブルリスト追加
                            If Not pmrdicTableInfoList.ContainsKey(strTargetTable) Then
                                pmrdicTableInfoList.Add(strTargetTable, strTargetTable)
                            End If

                            'テーブル詳細
                            If Not DicControl_BeforeTableList.ContainsKey(strTargetTable) Then
                                cllTableInfo = .PCLlIris.MCLlGetTableInfo(PSTrSchemaName, strTableName)

                                'テーブル情報からデータ格納用のDataTable定義を作成します。
                                If Not cllTableInfo Is Nothing Then
                                    dttTable_Before = New DataTable
                                    intReturn = MINtCreateDataTable(cllTableInfo, dttTable_Before)
                                    If intReturn <> csINTFunction_Ok Then
                                        'なんか書きます 畔柳
                                        Throw New Exception
                                    End If

                                    'TableInfoにDataTable定義を追加
                                    cllTableInfo.PDttTable = dttTable_Before
                                End If

                                DicControl_BeforeTableList.Add(strTargetTable, cllTableInfo)
                            End If

                        Next

                    Else
                        '////////////////////////////////////////////
                        '//
                        '// 単一比較
                        '//
                        '////////////////////////////////////////////


                        'スキーマ名＋テーブル名
                        strTargetTable = .PSTrTargetSchema & "." & .PSTrTargetTable

                        'テーブルリスト追加
                        If Not pmrdicTableInfoList.ContainsKey(strTargetTable) Then
                            pmrdicTableInfoList.Add(strTargetTable, strTargetTable)
                        End If

                        'テーブル詳細
                        If Not DicControl_BeforeTableList.ContainsKey(strTargetTable) Then
                            cllTableInfo = .PCLlIris.MCLlGetTableInfo(PSTrSchemaName, .PSTrTargetTable)

                            'テーブル情報からデータ格納用のDataTable定義を作成します。
                            If Not cllTableInfo Is Nothing Then
                                dttTable_Before = New DataTable
                                intReturn = MINtCreateDataTable(cllTableInfo, dttTable_Before)
                                If intReturn <> csINTFunction_Ok Then
                                    'なんか書きます 畔柳
                                    Throw New Exception
                                End If

                                'TableInfoにDataTable定義を追加
                                cllTableInfo.PDttTable = dttTable_Before
                            End If

                            DicControl_BeforeTableList.Add(strTargetTable, cllTableInfo)
                        End If
                    End If
                End If
            End With

            '【比較先】
            With FrmConnectionPanel_After
                If .PCLlIris IsNot Nothing Then
                    '比較テーブル
                    If .PSTrTargetTable = "*" Then
                        '////////////////////////////////////////////
                        '//
                        '// 全テーブル比較
                        '//
                        '////////////////////////////////////////////

                        'スキーマ内テーブルの取得
                        .PCLlIris.MIntGetSchemaTable(lstTargetTables, PSTrSchemaName)

                        For Each strTableName In lstTargetTables

                            'テーブル名にはスキーマ名が入っている場合一旦除外
                            If strTableName.IndexOf(".") >= 0 Then
                                strTableName = strTableName.Split("."c)(1)
                            End If

                            'スキーマ名＋テーブル名
                            strTargetTable = PSTrSchemaName & "." & strTableName

                            'テーブルリスト追加
                            If Not pmrdicTableInfoList.ContainsKey(strTargetTable) Then
                                pmrdicTableInfoList.Add(strTargetTable, strTargetTable)
                            End If

                            'テーブル詳細
                            If Not DicControl_AfterTableList.ContainsKey(strTargetTable) Then
                                cllTableInfo = .PCLlIris.MCLlGetTableInfo(PSTrSchemaName, strTableName)

                                'テーブル情報からデータ格納用のDataTable定義を作成します。
                                If Not cllTableInfo Is Nothing Then
                                    dttTable_After = New DataTable
                                    intReturn = MINtCreateDataTable(cllTableInfo, dttTable_After)
                                    If intReturn <> csINTFunction_Ok Then
                                        'なんか書きます 畔柳
                                        Throw New Exception
                                    End If

                                    'TableInfoにDataTable定義を追加
                                    cllTableInfo.PDttTable = dttTable_After
                                End If

                                DicControl_AfterTableList.Add(strTargetTable, cllTableInfo)
                            End If

                        Next

                    Else
                        '////////////////////////////////////////////
                        '//
                        '// 単一比較
                        '//
                        '////////////////////////////////////////////

                        'スキーマ名＋テーブル名
                        strTargetTable = .PSTrTargetSchema & "." & .PSTrTargetTable

                        'テーブルリスト
                        If Not pmrdicTableInfoList.ContainsKey(strTargetTable) Then
                            pmrdicTableInfoList.Add(strTargetTable, strTargetTable)
                        End If

                        'テーブル詳細
                        If Not DicControl_AfterTableList.ContainsKey(strTargetTable) Then
                            cllTableInfo = .PCLlIris.MCLlGetTableInfo(PSTrSchemaName, .PSTrTargetTable)

                            'テーブル情報からデータ格納用のDataTable定義を作成します。
                            If Not cllTableInfo Is Nothing Then
                                dttTable_After = New DataTable
                                intReturn = MINtCreateDataTable(cllTableInfo, dttTable_After)
                                If intReturn <> csINTFunction_Ok Then
                                    'なんか書きます 畔柳
                                    Throw New Exception
                                End If

                                'TableInfoにDataTable定義を追加
                                cllTableInfo.PDttTable = dttTable_After
                            End If

                            DicControl_AfterTableList.Add(strTargetTable, cllTableInfo)
                        End If
                    End If
                End If
            End With
        Catch ex As Exception
            Return csINTFunction_Error
        End Try

        '正常終了
        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' 対象テーブルレコードセット取得処理
    ''' </summary>
    ''' <param name="pmvstrTableName">テーブル名</param>
    ''' <param name="pmradoBefore">テーブル(前)レコードセット</param>
    ''' <param name="pmradoAfter">テーブル(後)レコードセット</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Public Function MINtSearch(ByVal pmvstrTableName As String,
                               ByRef pmrdrBefore As IDataReader,
                               ByRef pmrdrAfter As IDataReader
                               ) As Integer

        Dim intReturn As Integer

        Try
            '/////////////////////////////////////////////////////
            '//
            '// レコードセット取得処理
            '// 
            '/////////////////////////////////////////////////////

            'テーブル(前)
            With FrmConnectionPanel_Before
                If Not (.PCLlIris Is Nothing) Then
                    intReturn = MIntGetRecordset(pmvstrTableName, DicControl_BeforeTableList, .PCLlIris, pmrdrBefore)
                    If intReturn <> csINTFunction_Ok Then
                        'なんか書きます　畔柳

                        Throw New Exception
                    End If
                Else
                    pmrdrBefore = Nothing
                    Throw New Exception
                End If
            End With

            'テーブル(後)
            With FrmConnectionPanel_After
                If Not (.PCLlIris Is Nothing) Then
                    intReturn = MIntGetRecordset(pmvstrTableName, DicControl_BeforeTableList, .PCLlIris, pmrdrAfter)
                    If intReturn <> csINTFunction_Ok Then
                        'なんか書きます　畔柳

                        Throw New Exception
                    End If
                Else
                    pmrdrBefore = Nothing
                    Throw New Exception
                End If
            End With

        Catch ex As Exception

            '異常終了
            Return csINTFunction_Error
        End Try

        '正常終了
        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' 対象テーブルレコード数取得処理
    ''' </summary>
    ''' <param name="pmvstrTableName">テーブル名</param>
    ''' <param name="pmrlngRecordCount">レコード数</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Public Function MINtGetRecordCount(
                        ByVal pmvstrTableName As String,
                        ByRef pmrintRecordCount_Before As Integer,
                        ByRef pmrintRecordCount_After As Integer
                            ) As Integer

        Dim intReturn As Integer
        Dim strSourceText As String
        Dim strErrorMessage As String = "None"
        Dim strFieldName As String = "RecordCount"

        Dim drBefore As IDataReader = Nothing
        Dim drAfter As IDataReader = Nothing

        Try
            '検索用文字列作成
            strSourceText = "SELECT COUNT(*) AS " & strFieldName & " FROM " & pmvstrTableName

            'テーブル(前)
            'テーブル名確認
            If DicControl_BeforeTableList.ContainsKey(pmvstrTableName) = True Then
                '存在する場合
                intReturn = PFRmConnectionPanel_Before.PCLlIris.MIntExcuteQuery(strSourceText, drBefore, strErrorMessage)
                If intReturn <> csINTFunction_Ok Then

                    'エラー処理

                    'なんか書きます　畔柳
                End If

                '結果取得
                If drBefore.Read() Then
                    pmrintRecordCount_Before = Convert.ToUInt32(drBefore(strFieldName))
                End If

            End If

            'テーブル(後)
            'テーブル名確認
            If DicControl_AfterTableList.ContainsKey(pmvstrTableName) = True Then
                '存在する場合
                intReturn = PFRmConnectionPanel_After.PCLlIris.MIntExcuteQuery(strSourceText, drAfter, strErrorMessage)
                If intReturn <> csINTFunction_Ok Then

                    'エラー処理

                    'なんか書きます　畔柳
                End If

                '結果取得
                If drAfter.Read() Then
                    pmrintRecordCount_After = Convert.ToUInt32(drAfter(strFieldName))
                End If

            End If

        Catch ex As Exception

            '異常終了
            Return csINTFunction_Error

        Finally

            '片付け
            drBefore = Nothing
            drAfter = Nothing

        End Try

        '正常終了
        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' レコードセット取得処理
    ''' </summary>
    ''' <param name="pmvstrTableName">テーブル名</param>
    ''' <param name="pmvdicTableList">テーブル情報リスト</param>
    ''' <param name="pmvadoConMaster">マスタコネクション</param>
    ''' <param name="pmradoRecordset">レコードセット</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Private Function MIntGetRecordset(
                        ByVal pmvstrTableName As String,
                        ByVal pmvdicTableList As Dictionary(Of String, classlTableInfo),
                        ByVal pmvcllDBConnection As classlDBConnection_Iris,
                        ByRef pmrdrRecordset As IDataReader
                            ) As Integer

        Dim intReturn As Integer
        Dim strSql As String
        Dim strErrorMessage As String = "None"
        Dim cllTableInfo As classlTableInfo

        Try
            With pmvdicTableList
                'テーブル名確認
                If .ContainsKey(pmvstrTableName) = True Then
                    '存在する場合

                    cllTableInfo = .Item(pmvstrTableName)
                    strSql = String.Empty
                    strSql += "SELECT "
                    intReturn = csINTFunction_Cancel
                    For Each cllClumnInfo As classlColumnInfo In cllTableInfo.PDIcColumnInfo.Values
                        If intReturn = csINTFunction_Ok Then
                            strSql += ","
                        End If
                        strSql += pmvstrTableName & "." & cllClumnInfo.PSTrColumn_NAME
                        intReturn = csINTFunction_Ok
                    Next cllClumnInfo
                    strSql += " FROM " & pmvstrTableName
                    intReturn = csINTFunction_Cancel
                    For Each cllPrimaryKeyInfo As classlPrimaryKeyInfo In cllTableInfo.PDIcPrimaryKeyInfo.Values
                        If intReturn = csINTFunction_Ok Then
                            strSql += ","
                        Else
                            strSql += " ORDER BY "
                        End If
                        strSql += pmvstrTableName & "." & cllPrimaryKeyInfo.PSTrCOLUMN_NAME
                        intReturn = csINTFunction_Ok
                    Next cllPrimaryKeyInfo

                    'SQL実行
                    intReturn = pmvcllDBConnection.MIntExcuteQuery(strSql, pmrdrRecordset, strErrorMessage)
                    If intReturn <> csINTFunction_Ok Then

                        'なんか書きます　畔柳
                    End If

                Else
                    '上記以外

                    '引数設定
                    pmrdrRecordset = Nothing

                    'レコードなし
                    Return csINTFunction_NoRecord
                End If
            End With

        Catch ex As Exception

            'レコードセットを空にする
            pmrdrRecordset = Nothing

            '異常終了
            Return csINTFunction_Error
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function

    '##S EMC-1012-044 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    ''' <summary>
    ''' テーブルレイアウトのレコードセットを返却
    ''' </summary>
    ''' <param name="pmvstrTableName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MINtGetTableLayOut(ByVal pmvstrTableName As String,
                                       ByRef pmvadoRecordSet As ADODB.Recordset) As Integer

        'なんか書きます　畔柳

        'pmvadoRecordSet = New ADODB.Recordset
        ''pmvadoRecordSet = AdoConControl_BeforeMaster.OpenSchema(ADODB.SchemaEnum.adSchemaColumns, New Object() {Nothing, Nothing, pmvstrTableName, Nothing})
        'pmvadoRecordSet = AdoConControl_BeforeMaster.OpenSchema(ADODB.SchemaEnum.adSchemaColumns, New Object() {Nothing, Nothing, pmvstrTableName})

        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' テーブルのフィールドタイプを返却
    ''' </summary>
    ''' <param name="pmvtypDataType"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MSTrTranslateFromConstantToDataType(ByVal pmvtypDataType As ADODB.DataTypeEnum) As String

        Select Case pmvtypDataType
            Case ADODB.DataTypeEnum.adArray : Return "配列"                              '別のデータ型定数と組み合わされ、その配列を示すフラグ値
            Case ADODB.DataTypeEnum.adBigInt : Return "長長整数型"                       '-9,223,372,036,854,775,808 ～ 9,223,372,036,854,775,807
            Case ADODB.DataTypeEnum.adBinary : Return "バイナリ型"                       'バイナリ値（最大512byte?）
            Case ADODB.DataTypeEnum.adBoolean : Return "Yes/No型"                        'True / False
            Case ADODB.DataTypeEnum.adBSTR : Return "BSTR文字列型"                       'nullで終わる文字列（Unicode）
            Case ADODB.DataTypeEnum.adChapter : Return "adChapter型"                     '子行セットの行を識別する4バイトチャプター値
            Case ADODB.DataTypeEnum.adChar : Return "テキスト型"                         '文字列値
            Case ADODB.DataTypeEnum.adCurrency : Return "通貨型"                         '-922,337,203,685,477.5808 ～ 922,337,203,685,477.5807
            Case ADODB.DataTypeEnum.adDate : Return "日付/時刻型"                        '1899-12-30 00:00:00 ～ （倍精度浮動小数点数型）
            Case ADODB.DataTypeEnum.adDBDate : Return "日付型"                           '日付値 (yyyymmdd)
            Case ADODB.DataTypeEnum.adDBTime : Return "時刻型"                           '時刻値 (hhmmss)
            Case ADODB.DataTypeEnum.adDBTimeStamp : Return "日付/タイムスタンプ型"       'yyyymmddhhmmssおよび10億分の1桁までの分数
            Case ADODB.DataTypeEnum.adDecimal : Return "十進型"                          '固定の精度および桁数を持つ正確な数値（10進数で最大28桁?）
            Case ADODB.DataTypeEnum.adDouble : Return "倍精度浮動小数点型"               '有効桁数15桁の実数（おおよそ）
            Case ADODB.DataTypeEnum.adEmpty : Return "空"                                '値を指定しない
            Case ADODB.DataTypeEnum.adError : Return "エラーコード"                      '32ビットエラーコード
            Case ADODB.DataTypeEnum.adFileTime : Return "ファイルのタイムスタンプ"       '1601-01-01 00:00:00 ～ （100ナノ秒単位）
            Case ADODB.DataTypeEnum.adGUID : Return "レプリケーション ID 型"             '6進数32桁
            Case ADODB.DataTypeEnum.adIDispatch : Return "ポインタ型"                    'COMオブジェクトのIDispatchインターフェイスへのポインタ
            Case ADODB.DataTypeEnum.adInteger : Return "長整数型"                        '-2,147,483,648 ～ 2,147,483,647
            Case ADODB.DataTypeEnum.adIUnknown : Return "ポインタ型"                     'COMオブジェクトのIUnknownインターフェイスへのポインタ
            Case ADODB.DataTypeEnum.adLongVarBinary : Return "OLE オブジェクト型"        'ロングバイナリ値（可変長）
            Case ADODB.DataTypeEnum.adLongVarChar : Return "長い文字列型"                '長い文字列（可変長）
            Case ADODB.DataTypeEnum.adLongVarWChar : Return "メモ型"                     'nullで終わる長いUnicode文字列（可変長・ワイド文字）
            Case ADODB.DataTypeEnum.adNumeric : Return "NUMERIC型"                       '固定の精度および桁数を持つ正確な数値（19byte?）
            Case ADODB.DataTypeEnum.adPropVariant : Return "PROPVARIANT構造体"           'オートメーションPROPVARIANTを示す
            Case ADODB.DataTypeEnum.adSingle : Return "単精度浮動小数点型"               '有効桁数7桁の実数（おおよそ）
            Case ADODB.DataTypeEnum.adSmallInt : Return "整数型"                         '-32,768 ～ 32,767
            Case ADODB.DataTypeEnum.adTinyInt : Return "バイト型"                        '-128 ～ 127
            Case ADODB.DataTypeEnum.adUnsignedBigInt : Return "長長整数型"               '0 ～ 18,446,744,073,709,551,615
            Case ADODB.DataTypeEnum.adUnsignedInt : Return "長整数型"                    '0 ～ 4,294,967,295
            Case ADODB.DataTypeEnum.adUnsignedSmallInt : Return "整数型"                 '0 ～ 65,535
            Case ADODB.DataTypeEnum.adUnsignedTinyInt : Return "バイト型"                '0 ～ 255
            Case ADODB.DataTypeEnum.adUserDefined : Return "ユーザー定義型"              'ユーザー定義の変数
            Case ADODB.DataTypeEnum.adVarBinary : Return "バイナリ型"                    'バイナリ値（可変長）
            Case ADODB.DataTypeEnum.adVarChar : Return "テキスト型"                      '文字列（可変長）
            Case ADODB.DataTypeEnum.adVariant : Return "バリアント型"                    'オートメーションバリアント型 （Variant）
            Case ADODB.DataTypeEnum.adVarNumeric : Return "NUMERIC型"                    '数値（可変長）
            Case ADODB.DataTypeEnum.adVarWChar : Return "テキスト型"                     'nullで終わるUnicode文字列（可変長・ワイド文字）
            Case ADODB.DataTypeEnum.adWChar : Return "テキスト型"                        'nullで終わるUnicode文字列（ワイド文字）
            Case Else : Return ""
        End Select

    End Function
    '##E EMC-1012-044

    ''' <summary>
    ''' TableInfoからDatatable定義を作成
    ''' </summary>
    ''' <param name="pmvcllTableInfo">TableInfo</param>
    ''' <returns>正常終了=csINTFunction_Ok、異常終了=csINTFunction_Error</returns>
    ''' <remarks></remarks>
    Private Function MINtCreateDataTable(ByVal pmvcllTableInfo As classlTableInfo, ByRef pmrdttTable As DataTable) As Integer

        Dim intReturn As Integer
        Dim dicTable_ColumnInfo As Dictionary(Of String, classlColumnInfo)
        Dim dtcColumn As DataColumn

        Try
            'ColumnInfo取り出し
            dicTable_ColumnInfo = pmvcllTableInfo.PDIcColumnInfo

            'Column作成
            For Each cllColumnInfo As classlColumnInfo In dicTable_ColumnInfo.Values

                dtcColumn = New DataColumn
                With dtcColumn
                    'カラム名
                    .ColumnName = cllColumnInfo.PSTrColumn_NAME

                    '列型
                    .DataType = Type.GetType(cllColumnInfo.PSTrTYPE_NAME)

                    '最大文字数(String型のみ)
                    If .DataType = Type.GetType("System.String") Then
                        'Null許容（Man・Go！のデータがおかしいので、スキーマ情報に関わらず文字数無制限とします）
                        '.MaxLength = cllColumnInfo.PINtLENGTH
                        .MaxLength = -1

                    End If

                    'Null許容（Man・Go！のデータがおかしいので、スキーマ情報に関わらずNULL許可とします）
                    '.AllowDBNull = cllColumnInfo.PBLnNULLABLE
                    .AllowDBNull = True
                End With

                '列追加
                pmrdttTable.Columns.Add(dtcColumn)
            Next

            '正常終了
            intReturn = csINTFunction_Ok

        Catch ex As Exception
            '異常終了
            intReturn = csINTFunction_Error
        Finally
            '片付け
            dicTable_ColumnInfo = Nothing
        End Try

        Return intReturn
    End Function

#End Region
End Class

