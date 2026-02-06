Imports InterSystems.Data.IRISClient
Imports Windows.System

Public Class classlDBConnection_Iris

    Implements IclasslDBConnection

#Region "接続関連"

    ''' <summary>
    ''' ODBCコネクション - インスタンス
    ''' </summary>
    ''' <remarks></remarks>
    Private CllConnection As InterSystems.Data.IRISClient.IRISConnection


    Public ReadOnly Property PCLlConnection As System.Data.IDbConnection Implements IclasslDBConnection.PCLlConnection
        Get
            Return CllConnection
        End Get
    End Property


    ''' <summary>
    ''' 接続
    ''' </summary>
    ''' <param name="pmvstrConnectString">接続文字列</param>
    ''' <returns></returns>
    ''' <remarks>接続文字列で接続</remarks>
    Public Function MINtConnect(ByVal pmvstrConnectString As String, ByVal pmvstrParam As String, Optional ByRef pmvErrorMessage As String = "") As Integer Implements IclasslDBConnection.MINtConnect

        Dim IntReturn As Integer = 0

        Try

            CllConnection.ConnectionString = pmvstrConnectString

            CllConnection.Open()

        Catch ex As Exception

            pmvErrorMessage = "【接続失敗】" & ":" & ex.Message

            IntReturn = MINtDisConnect()

            Return csINTFunction_Error

        End Try


        Return csINTFunction_Ok

    End Function


    ''' <summary>
    ''' 接続解除
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks>IRIS接続を強制的に解除する</remarks>
    Public Function MINtDisConnect() As Integer Implements IclasslDBConnection.MINtDisConnect


        Try
            '接続されているときに限り解除処理
            If CllConnection.State = ConnectionState.Open Then
                CllConnection.Close()
            End If

        Catch ex As Exception

            Return csINTFunction_Error

        End Try

        Return csINTFunction_Ok

    End Function

#End Region

#Region "コンストラクタ"
    Public Sub New()
        CllConnection = New InterSystems.Data.IRISClient.IRISConnection
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()

        '接続されているなら解除してから
        Try
            If CllConnection.State = ConnectionState.Open Then
                MINtDisConnect()
            End If

        Catch ex As Exception

            Call MessageBox.Show("DB開放処理中" & System.Environment.NewLine & ex.Message, "エラー", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error)
        Finally
            CllConnection = Nothing
        End Try

    End Sub

#End Region

#Region "プロパティ"
    ''' <summary>
    ''' 接続状態
    ''' </summary>
    Public ReadOnly Property PENmConnectionState As System.Data.ConnectionState Implements IclasslDBConnection.PENmConnectionState
        Get
            Return CllConnection.State
        End Get
    End Property

#End Region

#Region "イベント"
    ''' <summary>
    ''' メッセージ送信イベント
    ''' </summary>
    ''' <remarks></remarks>
    Public Event SendMessage(ByVal pmvstrMessage As String, ByVal pmovIntStatue As Integer, ByVal pmovintUpdateMode As Integer) Implements IclasslDBConnection.SendMessage

    ''' <summary>
    ''' メッセージイベント呼び出し
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSendMessege(ByVal pmvstrMessage As String, Optional ByVal pmovIntStatue As Integer = 0, Optional ByVal pmovintUpdateMode As Integer = 0) Implements IclasslDBConnection.MSubSendMessege
        RaiseEvent SendMessage(pmvstrMessage, pmovIntStatue, pmovintUpdateMode)
    End Sub

#End Region

#Region "メソッド"
    ''' <summary>
    ''' テーブル存在チェック
    ''' </summary>
    ''' <param name="pmvstrTable"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntCheckTableExist(ByVal pmvstrTable As String) As Integer Implements IclasslDBConnection.MIntCheckTableExist

        Dim IntReturn As Integer = 0
        Dim strSQL As String = ""
        Dim strErrorMessage As String = ""

        strSQL = "Select count(*) From " & pmvstrTable

        IntReturn = MIntExcuteNonQuery(strSQL, strErrorMessage)

        If IntReturn = csINTFunction_Ok Then

            Call MSubSendMessege("テーブルが存在します:" & pmvstrTable)

            Return csINTFunction_Ok
        Else
            Call MSubSendMessege("テーブルが存在しません:" & pmvstrTable, csINTFunction_Ok, 1)
            Return csINTFunction_Error

        End If


    End Function

    ''' <summary>
    ''' SQL発行(結果あり)
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmrdtrReader"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmovCommandBehavior"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntExcuteQuery(ByVal pmvstrSQL As String,
                                    ByRef pmrdtrReader As IDataReader,
                                    Optional ByRef pmorstrErrorMessage As String = "",
                                    Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default,
                                    Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer Implements IclasslDBConnection.MIntExcuteQuery

        'パラメータなし
        Return MIntExcuteQuery(pmvstrSQL, pmrdtrReader, Nothing, pmorstrErrorMessage, pmovCommandBehavior, pmvobjTransaction)

    End Function

    ''' <summary>
    ''' SQL発行(パラメータあり・結果あり)
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmrdtrReader"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmovCommandBehavior"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntExcuteQuery(ByVal pmvstrSQL As String,
                                  ByRef pmrdtrReader As IDataReader,
                                  ByVal pmvlstparam As List(Of System.Data.IDataParameter),
                                  Optional ByRef pmorstrErrorMessage As String = "",
                                  Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default,
                                  Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer Implements IclasslDBConnection.MIntExcuteQuery

        Dim IntReturn As Integer = 0
        Dim cllISCSQL As New InterSystems.Data.IRISClient.IRISCommand

        '何もなければ正常
        IntReturn = csINTFunction_Ok

        Try
            cllISCSQL.CommandText = pmvstrSQL
            cllISCSQL.Connection = CllConnection
            cllISCSQL.CommandTimeout = 0
            cllISCSQL.Transaction = DirectCast(pmvobjTransaction, InterSystems.Data.IRISClient.IRISTransaction)

            'パラメータ指定がある場合は追加
            If pmvlstparam IsNot Nothing Then
                For Each param As InterSystems.Data.IRISClient.IRISParameter In pmvlstparam
                    cllISCSQL.Parameters.Add(param)
                Next
            End If

            pmrdtrReader = cllISCSQL.ExecuteReader(pmovCommandBehavior)

            If DirectCast(pmrdtrReader, InterSystems.Data.IRISClient.IRISDataReader).HasRows = False Then
                IntReturn = csINTFunction_NoRecord
            Else
                IntReturn = csINTFunction_Ok
            End If
        Catch exArgumentOutOfRangeException As ArgumentOutOfRangeException

            pmorstrErrorMessage = "パラメータ数を確認してください" & exArgumentOutOfRangeException.Message
            IntReturn = csINTFunction_Error

        Catch ex As Exception
            pmorstrErrorMessage = ex.Message.ToString
            IntReturn = csINTFunction_Error
        Finally
            cllISCSQL = Nothing

            Try
                If pmvobjTransaction IsNot Nothing AndAlso
                    pmvobjTransaction.Connection IsNot Nothing AndAlso
                    pmvobjTransaction.Connection.State = ConnectionState.Connecting Then
                    pmvobjTransaction.Rollback()
                End If

            Catch ex As Exception
                pmorstrErrorMessage = "トランザクションロールバックに失敗" & ex.Message
                IntReturn = csINTFunction_Error

            End Try

        End Try

        Return IntReturn

    End Function


    ''' <summary>
    ''' SQL発行（結果なし）
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmovCommandBehavior"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntExcuteNonQuery(ByVal pmvstrSQL As String,
                                       Optional ByRef pmorstrErrorMessage As String = "",
                                       Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default,
                                       Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer Implements IclasslDBConnection.MIntExcuteNonQuery

        'パラメータなし
        Return MIntExcuteNonQuery(pmvstrSQL, Nothing, pmorstrErrorMessage, pmovCommandBehavior, pmvobjTransaction)

    End Function

    ''' <summary>
    ''' SQL発行（パラメータあり・結果なし）
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmovCommandBehavior"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntExcuteNonQuery(ByVal pmvstrSQL As String, ByVal pmvlstparam As List(Of System.Data.IDataParameter),
                                       Optional ByRef pmorstrErrorMessage As String = "",
                                       Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default,
                                       Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer Implements IclasslDBConnection.MIntExcuteNonQuery

        Dim intReturn As Integer = 0
        Dim cllISCSQL As New InterSystems.Data.IRISClient.IRISCommand
        Dim strErrorMessage As String = ""

        '何もなければ正常
        intReturn = csINTFunction_Ok

        Try
            cllISCSQL.CommandText = pmvstrSQL
            cllISCSQL.Connection = CllConnection
            cllISCSQL.Transaction = DirectCast(pmvobjTransaction, InterSystems.Data.IRISClient.IRISTransaction)

            'パラメータ指定がある場合は追加
            If pmvlstparam IsNot Nothing Then
                For Each param As InterSystems.Data.IRISClient.IRISParameter In pmvlstparam
                    cllISCSQL.Parameters.Add(param)
                Next
            End If

            intReturn = cllISCSQL.ExecuteNonQuery()

            If intReturn > 0 Then

                Return intReturn

            ElseIf intReturn = 0 Then
                Return csINTFunction_NoRecord
            Else
                'Insert,Update 以外は-1が返る

                Return csINTFunction_Ok
            End If

        Catch exArgumentOutOfRangeException As ArgumentOutOfRangeException

            pmorstrErrorMessage = "パラメータ数を確認してください" & exArgumentOutOfRangeException.Message
            Return csINTFunction_Error

        Catch ex As Exception

            pmorstrErrorMessage = ex.Message.ToString
            Return csINTFunction_Error

        Finally

            cllISCSQL.Dispose()
            cllISCSQL = Nothing
        End Try


    End Function

    ''' <summary>
    ''' スキーマ情報から取得
    ''' </summary>
    ''' <param name="pmvstrSchemadata"></param>
    ''' <param name="pmvstrtablename"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MDtaGetSchemaData(ByVal pmvstrSchemadata As String, ByVal pmvstrtablename As String) As DataTable Implements IclasslDBConnection.MDtaGetSchemaData

        Try
            Select Case pmvstrSchemadata
                Case "PrimaryKeys", "Columns", "INDEXES"
                    Dim strTableInfo() As String
                    strTableInfo = pmvstrtablename.Split("."c)
                    Select Case strTableInfo.Length
                        Case 1
                            Return MDtaGetSchemaData(pmvstrSchemadata, New String() {Nothing, Nothing, strTableInfo(0)})
                        Case 2
                            Return MDtaGetSchemaData(pmvstrSchemadata, New String() {Nothing, strTableInfo(0), strTableInfo(1)})
                        Case 3

                    End Select

                Case ""
                    Return Nothing
            End Select

        Catch ex As Exception
            Return Nothing
        End Try

        Return Nothing

    End Function

    ''' <summary>
    ''' スキーマ情報から取得
    ''' </summary>
    ''' <param name="pmvstrSchemadata"></param>
    ''' <param name="pmvstrParameter"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MDtaGetSchemaData(ByVal pmvstrSchemadata As String, ByVal pmvstrParameter As String()) As DataTable Implements IclasslDBConnection.MDtaGetSchemaData

        Try
            Return CllConnection.GetSchema(pmvstrSchemadata, pmvstrParameter)
        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    ''' <summary>
    ''' テーブルのINDEX情報を取得する
    ''' </summary>
    ''' <param name="pmvstrTableName"></param>
    ''' <param name="pmrdicIndexInfo"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntGetINDEXInfo(ByVal pmvstrTableName As String,
                                    ByRef pmrdicIndexInfo As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String)))
                                     ) As Integer Implements IclasslDBConnection.MIntGetINDEXInfo
        Dim intReturn As Integer = 0
        Dim intCounter As Integer

        Dim lstFieldName As New List(Of String)
        Dim lstFieldType As New List(Of String)

        Dim strErrorMessage As String = ""

        '##### SQLを発行してインデックスを作成する
        Dim dta As New DataTable

        'テーブルインデックス情報格納ディクショナリ
        'Dictionary(インデックス名 ,Dictionary(フィールド名 ,Dictionary(項目名,項目値)))
        Dim dicIndexInfo As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String)))

        'Dictionary(フィールド名 ,Dictionary(項目名,項目値))
        Dim dicIndexInfo_Field As New Dictionary(Of String, Dictionary(Of String, String))

        'Dictionary(項目名,項目値)
        Dim dicIndexInfo_Contens As New Dictionary(Of String, String)

        'スキーマ取得制限値格納用文字列配列
        Dim dtaRow As DataRow
        Dim strIndex_Name As String
        Dim strIndex_Field As String
        Dim strIndex_Contens As String

        'dta = CllMDB.PCLlMDB.GetSchema("PrimaryKeys", New String() {Nothing, Nothing, StrMdbTable})
        'dgvTableInfo.DataSource = dta
        'strPrimaryIndex = CType(dta.Rows(0)("PK_NAME"), String)

        dta = MDtaGetSchemaData("Columns", pmvstrTableName)
        'dgvTableInfo.DataSource = dta

        dta = MDtaGetSchemaData("INDEXES", pmvstrTableName)
        'dgvTableInfo.DataSource = dta

        strIndex_Name = ""
        strIndex_Field = ""

        'スキーマ情報をまわしてインデックスディクショナリを作成
        For Each dtaRow In dta.Rows

            '項目ディクショナリを初期化
            dicIndexInfo_Contens = New Dictionary(Of String, String)

            'Arrayを回して項目部分を作成
            For intCounter = 0 To dtaRow.ItemArray.Count - 1

                '項目名称を取得
                strIndex_Contens = dtaRow.Table.Columns(intCounter).ColumnName

                '未登録なら追加
                If dicIndexInfo_Contens.ContainsKey(strIndex_Contens) = False Then
                    dicIndexInfo_Contens.Add(strIndex_Contens, "")
                End If

                '更新
                dicIndexInfo_Contens(strIndex_Contens) = dtaRow.ItemArray(intCounter).ToString()

            Next

            If strIndex_Name <> dtaRow.Item("INDEX_NAME").ToString Then

                'インデックス名が切り替わったタイミングでインデックスフィールドディクショナリを初期化
                dicIndexInfo_Field = New Dictionary(Of String, Dictionary(Of String, String))

                'インデックス名
                strIndex_Name = dtaRow.Item("INDEX_NAME").ToString

                '未登録な場合は新規追加　登録済みの場合はすでに作成してあるフィールド情報を取得
                If dicIndexInfo.ContainsKey(strIndex_Name) = False Then
                    dicIndexInfo.Add(strIndex_Name, dicIndexInfo_Field)
                Else
                    dicIndexInfo_Field = dicIndexInfo(strIndex_Name)
                End If

            End If

            If strIndex_Field <> dtaRow.Item("COLUMN_NAME").ToString Then

                '列名
                strIndex_Field = dtaRow.Item("COLUMN_NAME").ToString

                If dicIndexInfo_Field.ContainsKey(strIndex_Field) = False Then
                    dicIndexInfo_Field.Add(strIndex_Field, New Dictionary(Of String, String))
                End If

            End If

            '更新
            dicIndexInfo_Field(strIndex_Field) = dicIndexInfo_Contens
            dicIndexInfo(strIndex_Name) = dicIndexInfo_Field

        Next

        '作成したINDEX情報をセット
        pmrdicIndexInfo = dicIndexInfo
        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' テーブルのINDEX情報を取得する
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntGetINDEXInfo(ByRef pmrcllTableInfo As classlTableInfo) As Integer Implements IclasslDBConnection.MIntGetINDEXInfo

        Dim IntReturn As Integer = 0
        Dim lstFieldName As New List(Of String)
        Dim lstFieldType As New List(Of String)

        Dim strErrorMessage As String = ""

        '##### SQLを発行してインデックスを作成する
        Dim dta As New DataTable

        'Dictionary(フィールド名 ,Dictionary(項目名,項目値))
        Dim cllIndexInfo As classlIndexInfo
        cllIndexInfo = New classlIndexInfo

        'Dictionary(項目名,項目値)
        Dim cllIndexData As classlIndexData
        cllIndexData = New classlIndexData
        cllIndexData.PDIcIndexInfo_Contens = New Dictionary(Of String, String)

        Dim dtaRow As DataRow
        Dim strIndex_Name As String
        Dim strIndex_Field As String
        Dim strIndex_Contens As String

        'スキーマ情報を取得する
        dta = MDtaGetSchemaData("INDEXES", pmrcllTableInfo.PSTrSchemaName & "." & pmrcllTableInfo.PSTrTableName)

        strIndex_Name = ""
        strIndex_Field = ""

        'スキーマ情報をまわしてインデックスディクショナリを作成
        For Each dtaRow In dta.Rows

            '項目ディクショナリを初期化
            cllIndexData = New classlIndexData

            'Arrayを回して項目部分を作成
            For intCounter = 0 To dtaRow.ItemArray.Count - 1

                '項目名称を取得
                strIndex_Contens = dtaRow.Table.Columns(intCounter).ColumnName

                '未登録なら追加
                If cllIndexData.PDIcIndexInfo_Contens.ContainsKey(strIndex_Contens) = False Then
                    cllIndexData.PDIcIndexInfo_Contens.Add(strIndex_Contens, "")
                End If

                '更新
                cllIndexData.PDIcIndexInfo_Contens(strIndex_Contens) = dtaRow.ItemArray(intCounter).ToString()

            Next
            If String.Compare(cllIndexData.PDIcIndexInfo_Contens("INDEX_NAME"), "PrimaryKey", True) = 0 Then
                'cllIndexData.PDIcIndexInfo_Contens("NON_UNIQUE") = "0"
            Else
                cllIndexData.PDIcIndexInfo_Contens("NON_UNIQUE") = "1"
            End If
            If strIndex_Name <> dtaRow.Item("INDEX_NAME").ToString Then

                'インデックス名
                strIndex_Name = dtaRow.Item("INDEX_NAME").ToString

                '未登録な場合は新規追加　登録済みの場合はすでに作成してあるフィールド情報を取得
                If pmrcllTableInfo.PDIcIndexInfo.ContainsKey(strIndex_Name) = False Then

                    'インデックス名が切り替わったタイミングでインデックスフィールドディクショナリを初期化
                    cllIndexInfo = New classlIndexInfo
                    cllIndexInfo.PSTrName = strIndex_Name

                    pmrcllTableInfo.PDIcIndexInfo.Add(strIndex_Name, cllIndexInfo)

                Else
                    cllIndexInfo = pmrcllTableInfo.PDIcIndexInfo(strIndex_Name)
                End If

            End If

            If strIndex_Field <> dtaRow.Item("COLUMN_NAME").ToString Then

                '列名
                strIndex_Field = dtaRow.Item("COLUMN_NAME").ToString
                If cllIndexInfo.PDIcInfo.ContainsKey(strIndex_Field) = False Then
                    cllIndexInfo.PDIcInfo.Add(strIndex_Field, cllIndexData)
                End If

            End If

            '更新

            cllIndexInfo.PDIcInfo(strIndex_Field) = cllIndexData
            pmrcllTableInfo.PDIcIndexInfo(strIndex_Name) = cllIndexInfo

        Next

        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' カラム情報取得
    ''' </summary>
    ''' <param name="pmrcllTableInfo"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function MIntGetColumnInfo(ByRef pmrcllTableInfo As classlTableInfo) As Integer Implements IclasslDBConnection.MIntGetColumnInfo

        Dim intReturn As Integer = 0

        Dim strDeffineField As String = ""
        Dim intCounter As Integer
        Dim strErrorMessage As String = ""
        Dim strType As String
        Dim dta As New DataTable
        Dim cllColumnInfo As classlColumnInfo
        cllColumnInfo = New classlColumnInfo

        'MDBのテーブル情報を取得
        Try
            'スキーマ情報を取得
            dta = MDtaGetSchemaData("Columns", pmrcllTableInfo.PSTrSchemaName & "." & pmrcllTableInfo.PSTrTableName)

            'カラム情報を登録する
            For intCounter = 0 To dta.Rows.Count - 1

                cllColumnInfo = New classlColumnInfo

                'フィールド取得
                cllColumnInfo.PSTrColumn_NAME = dta.Rows(intCounter)("COLUMN_NAME").ToString
                cllColumnInfo.PINtLENGTH = Integer.Parse(dta.Rows(intCounter)("LENGTH").ToString)
                cllColumnInfo.PBLnNULLABLE = CType(dta.Rows(intCounter).Item("NULLABLE"), Boolean)
                strType = dta.Rows(intCounter)("TYPE_NAME").ToString

                'まだまだあるけどとりあえずこれで

                Select Case strType.ToUpper
                    Case "VARCHAR", "CHAR", "LONGCHAR"
                        strType = "System.String"
                    Case "SMALLINT"
                        strType = "System.Int16"
                    Case "INTEGER", "NUMERIC"
                        '##S TRMC-9999-999 ctc畔柳（Man・Go!対応）
                        'strType = "System.Integer"
                        strType = "System.Int32"
                        '##E TRMC-9999-999
                    Case "BIGINT"
                        strType = "System.Int64"
                    Case "BIT"
                        strType = "System.Boolean"
                    Case "BYTE"
                        '##S TRMC-9999-999 ctc畔柳（Man・Go!対応）
                        'strType = "System.Integer"
                        strType = "System.Int32"
                        '##E TRMC-9999-999
                    Case "TIMESTAMP"
                        strType = "System.DateTime"
                    Case Else
                        strType = "None"
                End Select

                cllColumnInfo.PSTrTYPE_NAME = strType
                pmrcllTableInfo.PDIcColumnInfo.Add(cllColumnInfo.PSTrColumn_NAME, cllColumnInfo)

            Next

        Catch ex As Exception

            Call MSubSendMessege(pmrcllTableInfo.PSTrTableName & " Create Table SQL作成失敗しました" & System.Environment.NewLine & ex.Message, csINTFunction_Error)
            intReturn = csINTFunction_Error

        Finally

        End Try

        Return intReturn

    End Function

    '##S TRMC-9999-000 2025/08 ctc)畔柳（Man・Go！用カスタマイズ）
    ''' <summary>
    ''' PrimaryKey情報取得
    ''' </summary>
    ''' <param name="pmvcllTableInfo"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function MIntGetPrimaryKeyInfo(ByRef pmrcllTableInfo As classlTableInfo) As Integer Implements IclasslDBConnection.MIntGetPrimaryKeyInfo

        Dim intReturn As Integer = csINTFunction_Ok
        Dim intCounter As Integer

        Dim dta As New DataTable

        Dim cllPrimaryKeyInfo As classlPrimaryKeyInfo


        Try
            'スキーマ情報を取得
            dta = MDtaGetSchemaData("PrimaryKeys", pmrcllTableInfo.PSTrSchemaName & "." & pmrcllTableInfo.PSTrTableName)

            'ディクショナリ作成
            For intCounter = 0 To dta.Rows.Count - 1

                'PrimaryKeyInfoクラス初期化
                cllPrimaryKeyInfo = New classlPrimaryKeyInfo

                'フィールド取得
                cllPrimaryKeyInfo.PSTrTABLE_CAT = dta.Rows(intCounter)("TABLE_CAT").ToString
                cllPrimaryKeyInfo.PSTrTABLE_SCHEM = dta.Rows(intCounter)("TABLE_SCHEM").ToString
                cllPrimaryKeyInfo.PSTrTABLE_NAME = dta.Rows(intCounter)("TABLE_NAME").ToString
                cllPrimaryKeyInfo.PSTrCOLUMN_NAME = dta.Rows(intCounter)("COLUMN_NAME").ToString
                cllPrimaryKeyInfo.PSTrKEY_SEQ = dta.Rows(intCounter)("KEY_SEQ").ToString
                cllPrimaryKeyInfo.PSTrPK_NAME = dta.Rows(intCounter)("PK_NAME").ToString

                pmrcllTableInfo.PDIcPrimaryKeyInfo.Add(cllPrimaryKeyInfo.PSTrCOLUMN_NAME, cllPrimaryKeyInfo)

            Next

        Catch ex As Exception
            Call MSubSendMessege(pmrcllTableInfo.PSTrTableName & "プライマリキー情報の作成に失敗しました" & System.Environment.NewLine & ex.Message, csINTFunction_Error)
            intReturn = csINTFunction_Error
        End Try


        Return intReturn
    End Function
    '##E TRMC-9999-000


    ''' <summary>
    ''' テーブル情報を取得
    ''' </summary>
    ''' <param name="pmvStrTableName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MCLlGetTableInfo(ByVal pmvStrSchemaName As String, ByVal pmvStrTableName As String) As classlTableInfo Implements IclasslDBConnection.MCLlGetTableInfo

        Dim cllTableInfo As classlTableInfo
        Dim intReturn As Integer

        'テーブル情報作成
        cllTableInfo = New classlTableInfo(pmvStrSchemaName, pmvStrTableName)

        '列情報の取得
        intReturn = MIntGetColumnInfo(cllTableInfo)
        If intReturn <> csINTFunction_Ok Then
            MSubSendMessege("列情報の取得に失敗しました", 0)
            Return Nothing
        End If

        'インデックス情報の取得
        intReturn = MIntGetINDEXInfo(cllTableInfo)
        If intReturn <> csINTFunction_Ok Then
            MSubSendMessege("インデックス情報の取得に失敗しました", 0)
            Return Nothing
        End If

        '主キー情報の取得
        intReturn = MIntGetPrimaryKeyInfo(cllTableInfo)
        If intReturn <> csINTFunction_Ok Then
            MSubSendMessege("PrimaryKey情報の取得に失敗しました", 0)
            Return Nothing
        End If
        Return cllTableInfo

    End Function

    ''' <summary>
    ''' テーブルを作成
    ''' </summary>
    ''' <param name="pmvcllTableInfo">テーブル情報</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntCreateTable(ByVal pmvcllTableInfo As classlTableInfo) As Integer Implements IclasslDBConnection.MIntCreateTable

        Dim intReturn As Integer = 0
        Dim strTableCreateSQL As String
        Dim strDeffineField As String = ""
        Dim strFieldName As String
        Dim strFieldType As String
        Dim strFieldLength As String
        Dim strErrorMessage As String = ""
        Dim strColumnKeyInfo As String = ""
        Dim strSQL_IndexInfo As String
        Dim strSQL_IndexField As String
        Dim blnPraimaryFlg As Boolean

        strSQL_IndexInfo = ""
        strSQL_IndexField = ""
        blnPraimaryFlg = False

        'IRISの予約語の取得
        Dim lstReserveWords As List(Of String)
        lstReserveWords = New List(Of String)
        intReturn = MIntGetRserveWord(lstReserveWords)
        If intReturn <> csINTFunction_Ok Then
            MSubSendMessege("予約語の取得に失敗しました。", csINTFunction_Error)
        End If

        For Each cllIndexInfo As classlIndexInfo In pmvcllTableInfo.PDIcIndexInfo.Values
            'インデックス名
            If System.String.IsNullOrEmpty(strSQL_IndexInfo) = False Then
                strSQL_IndexInfo = strSQL_IndexInfo & "," & System.Environment.NewLine
            End If

            strSQL_IndexField = ""
            blnPraimaryFlg = False
            For Each kvpField As KeyValuePair(Of String, classlIndexData) In cllIndexInfo.PDIcInfo

                strFieldName = kvpField.Key
                'フィールド名が予約語と一致する場合は　"_"　を追加する
                If lstReserveWords.Contains(strFieldName.ToLower) = True Then
                    strFieldName = "_" & strFieldName
                End If

                If System.String.IsNullOrEmpty(strSQL_IndexField) = False Then
                    strSQL_IndexField = strSQL_IndexField & ","
                End If

                If kvpField.Value.PDIcIndexInfo_Contens("NON_UNIQUE") = "0" Then
                    blnPraimaryFlg = True
                End If

                'フィールド名
                strSQL_IndexField = strSQL_IndexField & strFieldName

            Next

            If blnPraimaryFlg = True Then
                strSQL_IndexInfo = strSQL_IndexInfo & "CONSTRAINT " & cllIndexInfo.PSTrName & " PRIMARY KEY " & "(" & strSQL_IndexField & ")"
                Exit For
            End If

        Next

        If System.String.IsNullOrEmpty(strSQL_IndexInfo) = False Then
            strSQL_IndexInfo = "," & System.Environment.NewLine & strSQL_IndexInfo
        End If


        strTableCreateSQL = ""

        'テーブル情報からSQLを作成
        Try

            strTableCreateSQL = "Create Table " & pmvcllTableInfo.PSTrTableName & "("

            For Each cllColumnInfo As classlColumnInfo In pmvcllTableInfo.PDIcColumnInfo.Values

                If strDeffineField = "" Then
                Else
                    strDeffineField &= ","
                End If

                'フィールド取得
                strFieldLength = cllColumnInfo.PINtLENGTH.ToString
                strFieldName = cllColumnInfo.PSTrColumn_NAME

                'フィールド名が予約語と一致する場合は　"_"　を追加する
                If lstReserveWords.Contains(strFieldName.ToLower) = True Then
                    strFieldName = "_" & strFieldName
                End If

                strColumnKeyInfo = ""

                'NULLを許可しない
                If cllColumnInfo.PBLnNULLABLE = False Then
                    strColumnKeyInfo = strColumnKeyInfo & "NOT NULL "
                End If

                Select Case cllColumnInfo.PSTrTYPE_NAME

                    Case "System.String"
                        strFieldType = "CHAR"
                        strFieldLength = "(" & strFieldLength & ")"
                    Case "System.Int32", "System.Int16", "System.Integer"

                        strFieldType = "INTEGER"
                        strFieldLength = "(" & strFieldLength & ")"
                        strFieldLength = ""

                    Case "System.DateTime"

                        strFieldType = "TIMESTAMP"
                        strFieldLength = ""

                    Case "System.Boolean"

                        strFieldType = "BIT"
                        strFieldLength = ""

                    Case "System.Byte"

                        strFieldType = "INTEGER"
                        strFieldLength = ""

                    Case Else

                        strFieldType = cllColumnInfo.PSTrTYPE_NAME
                        strFieldLength = "(" & strFieldLength & ")"

                End Select

                strDeffineField = strDeffineField & System.Environment.NewLine()
                strDeffineField = strDeffineField & """" & strFieldName & """" & " "
                strDeffineField = strDeffineField & strFieldType & strFieldLength & " " & strColumnKeyInfo

            Next

        Catch ex As Exception

            Call MSubSendMessege(pmvcllTableInfo.PSTrTableName & " Create Table SQL作成失敗しました" & System.Environment.NewLine & ex.Message, csINTFunction_Error)
            intReturn = csINTFunction_Error

        Finally

        End Try


        'SQlの作成に失敗しているときは処理終了
        If intReturn <> csINTFunction_Ok Then
            Return intReturn
        End If

        strTableCreateSQL = strTableCreateSQL & strDeffineField & strSQL_IndexInfo & System.Environment.NewLine & ")"

        'SQL実行(CreateTable)
        intReturn = MIntExcuteNonQuery(strTableCreateSQL, strErrorMessage)

        If intReturn = csINTFunction_Ok Then
            Call MSubSendMessege("テーブルを作成しました" & System.Environment.NewLine & strTableCreateSQL, 0, 1)

        Else
            Call MSubSendMessege("SQL実行に失敗:" & strErrorMessage & System.Environment.NewLine() & strTableCreateSQL, intReturn)
            Return intReturn
        End If


        'インデックス情報を元にインデックスを構築する
        strSQL_IndexInfo = ""
        strSQL_IndexField = ""
        blnPraimaryFlg = False

        For Each cllIndexInfo As classlIndexInfo In pmvcllTableInfo.PDIcIndexInfo.Values

            If System.String.IsNullOrEmpty(strSQL_IndexInfo) = False Then
                strSQL_IndexInfo = strSQL_IndexInfo & "," & System.Environment.NewLine
            End If

            strSQL_IndexField = ""
            blnPraimaryFlg = False


            For Each kvpField As KeyValuePair(Of String, classlIndexData) In cllIndexInfo.PDIcInfo

                strFieldName = kvpField.Key
                'フィールド名が予約語と一致する場合は　"_"　を追加する
                If lstReserveWords.Contains(strFieldName.ToLower) = True Then
                    strFieldName = "_" & strFieldName
                End If

                If System.String.IsNullOrEmpty(strSQL_IndexField) = False Then
                    strSQL_IndexField = strSQL_IndexField & ","
                End If

                If kvpField.Value.PDIcIndexInfo_Contens("NON_UNIQUE") = "0" Then
                    blnPraimaryFlg = True
                End If

                'フィールド名
                strSQL_IndexField = strSQL_IndexField & strFieldName

            Next

            'プライマリインデックス以外なら追加
            If blnPraimaryFlg = False Then
                strSQL_IndexInfo = "CREATE UNIQUE INDEX " & cllIndexInfo.PSTrName & " ON " & pmvcllTableInfo.PSTrTableName & "(" & strSQL_IndexField & ")"

                'SQL実行(Create Index)
                intReturn = MIntExcuteNonQuery(strSQL_IndexInfo, strErrorMessage)

                If intReturn = csINTFunction_Ok Then
                    Call MSubSendMessege("インデックスを作成しました" & System.Environment.NewLine & strSQL_IndexInfo, 0, 1)
                Else
                    Call MSubSendMessege("SQL実行に失敗:" & strErrorMessage & System.Environment.NewLine & strSQL_IndexInfo, intReturn)
                End If

            End If

        Next

        Return intReturn

    End Function

    ''' <summary>
    ''' テーブルの値を更新
    ''' </summary>
    ''' <param name="pmvstrTableName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntUpdateTable(ByVal pmvstrTableName As String, ByVal pmvdtrReader As IDataReader, ByVal pmvcllTableInfo As classlTableInfo) As Integer Implements IclasslDBConnection.MIntUpdateTable


        Dim IntReturn As Integer = 0
        Dim strInsertSQL As String = ""
        Dim strInsertSQLField As String = ""
        Dim strInsertSQLValue As String = ""
        Dim strUpdateSQL As String = ""
        Dim intCounter As Integer
        Dim strFieldValue As String
        Dim strErrorMessage As String = ""

        Dim strFieldName As String

        'IRISの予約語の取得
        Dim lstReserveWords As List(Of String)
        lstReserveWords = New List(Of String)
        IntReturn = MIntGetRserveWord(lstReserveWords)
        If IntReturn <> csINTFunction_Ok Then
            MSubSendMessege("予約語の取得に失敗しました。", csINTFunction_Error)
        End If


        'テーブルの有無をチェック
        IntReturn = MIntCheckTableExist(pmvstrTableName)

        If IntReturn <> 0 Then

            Return csINTFunction_Error

        End If

        'テーブル内のデータを削除
        IntReturn = MIntTrancuteTable(pmvstrTableName)

        '削除できなければ処理終了
        If IntReturn <> 0 Then Return csINTFunction_Error

        '挿入用カラム情報を取得
        For intCounter = 0 To pmvdtrReader.FieldCount - 1
            If strInsertSQLField = "" Then
            Else
                strInsertSQLField &= ","
            End If

            strFieldName = pmvdtrReader.GetName(intCounter).ToString
            'フィールド名が予約語と一致する場合は　"_"　を追加する
            If lstReserveWords.Contains(strFieldName.ToLower) = True Then
                strFieldName = "_" & strFieldName
            End If

            strInsertSQLField &= """" & strFieldName & """"
        Next

        'リストからデータを取得しSQLを作る
        Try

            Do While pmvdtrReader.Read = True

                strInsertSQL = ""
                strInsertSQL = "Insert Into " & pmvstrTableName
                strInsertSQLValue = ""
                For intCounter = 0 To pmvdtrReader.FieldCount - 1

                    If strInsertSQLValue = "" Then

                    Else
                        strInsertSQLValue &= ","
                    End If

                    '挿入する値を取得
                    strFieldValue = pmvdtrReader.Item(intCounter).ToString

                    Select Case pmvdtrReader.GetFieldType(intCounter).ToString

                        Case "System.String"

                            'ヘッダがあった場合は取り除く
                            If strFieldValue.IndexOf("<?xml") = 0 Then
                                strFieldValue = strFieldValue.Remove(0, strFieldValue.IndexOf(">") + 1)
                            End If

                            strInsertSQLValue &= "'" & strFieldValue & "'"

                        Case "System.Int16"
                            If strFieldValue Is Nothing OrElse strFieldValue = "" Then
                                strFieldValue = "NULL"
                            End If

                            strInsertSQLValue &= strFieldValue

                        Case "System.Int32"
                            If strFieldValue Is Nothing OrElse strFieldValue = "" Then
                                strFieldValue = "NULL"
                            End If

                            strInsertSQLValue &= strFieldValue
                        Case "System.Boolean"

                            If strFieldValue = "True" Then
                                strFieldValue = "1"
                            Else
                                strFieldValue = "0"
                            End If

                            strInsertSQLValue &= strFieldValue

                        Case "System.DateTime"

                            strFieldValue = CDate(strFieldValue).ToString("yyyy-MM-dd HH:mm:ss")
                            strInsertSQLValue &= "'" & strFieldValue & "'"

                        Case "System.Byte"
                            If strFieldValue Is Nothing OrElse strFieldValue = "" Then
                                strFieldValue = "NULL"
                            End If

                            strInsertSQLValue &= strFieldValue

                        Case Else

                    End Select


                Next

                strInsertSQL = strInsertSQL & " ( " & strInsertSQLField & ") Values (" & strInsertSQLValue & ") "

                IntReturn = MIntExcuteNonQuery(strInsertSQL, strErrorMessage)

                If IntReturn = csINTFunction_Ok Then

                    Call MSubSendMessege("SQL成功:" & strInsertSQL)

                Else

                    Call MSubSendMessege("SQL実行に失敗:" & strErrorMessage & System.Environment.NewLine() & strInsertSQL, IntReturn)

                End If

            Loop


        Catch ex As Exception

            Call MSubSendMessege("更新失敗:" & ex.Message, csINTFunction_Error)

        End Try


        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' テーブル内の全データ削除
    ''' </summary>
    ''' <param name="pmvstrTableName">対象のテーブル</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function MIntTrancuteTable(ByVal pmvstrTableName As String) As Integer Implements IclasslDBConnection.MIntTrancuteTable

        Dim IntReturn As Integer = 0
        Dim strSQL As String = ""

        Dim strUpdateSQL As String = ""

        Dim strMdbTableName As String = ""
        Dim strErrorMessage As String = ""

        strSQL = "TRUNCATE TABLE " & pmvstrTableName

        '削除実施
        IntReturn = MIntExcuteNonQuery(strSQL, strErrorMessage)

        If IntReturn = csINTFunction_Ok Then

            Call MSubSendMessege("データ削除成功:" & strSQL)

        Else

            Call MSubSendMessege("データ削除失敗:" & strErrorMessage, IntReturn)

        End If


        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' 予約語の取得
    ''' </summary>
    ''' <param name="pmrlstReserveWords"></param>
    ''' <param name="pmvstrSchema"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntGetRserveWord(ByRef pmrlstReserveWords As System.Collections.Generic.List(Of String), Optional ByVal pmvstrSchema As String = "") As Integer Implements IclasslDBConnection.MIntGetRserveWord

        Dim IntReturn As Integer = 0

        Dim cllIRISSQL As New InterSystems.Data.IRISClient.IRISCommand
        Dim cllIRISReader As InterSystems.Data.IRISClient.IRISDataReader

        Try
            cllIRISSQL.CommandText = "call %Library.SQLCatalog_SQLReservedWords"
            cllIRISSQL.Connection = CllConnection
            cllIRISReader = cllIRISSQL.ExecuteReader()

        Catch ex As Exception

            cllIRISReader = Nothing

        End Try

        pmrlstReserveWords.Clear()

        Dim strReserveWord As String

        If cllIRISReader IsNot Nothing Then
            Do Until cllIRISReader.Read = False

                strReserveWord = cllIRISReader(0).ToString.ToLower
                pmrlstReserveWords.Add(strReserveWord)

            Loop

        End If

        Return csINTFunction_Ok
    End Function


    ''' <summary>
    ''' スキーマ一覧の取得
    ''' </summary>
    ''' <param name="pmrlstSchema"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntGetSchema(ByRef pmrlstSchema As System.Collections.Generic.List(Of String)) As Integer Implements IclasslDBConnection.MIntGetSchema

        Dim IntReturn As Integer = 0

        Dim cllIRISSQL As New InterSystems.Data.IRISClient.IRISCommand
        Dim cllIRISReader As InterSystems.Data.IRISClient.IRISDataReader

        Try
            cllIRISSQL.CommandText = "call %Library.SQLCatalog_SQLTables"
            cllIRISSQL.Connection = CllConnection
            cllIRISReader = cllIRISSQL.ExecuteReader()

        Catch ex As Exception

            cllIRISReader = Nothing

        End Try

        pmrlstSchema.Clear()

        Dim strShcemaName As String

        If cllIRISReader IsNot Nothing Then
            Do Until cllIRISReader.Read = False

                strShcemaName = cllIRISReader(0).ToString.Split("."c)(0)

                '未登録の場合のみ追加
                If pmrlstSchema.Contains(strShcemaName) = False Then
                    pmrlstSchema.Add(strShcemaName)

                End If

            Loop

        End If

        Return csINTFunction_Ok
    End Function

    ''' <summary>
    ''' テーブル一覧の取得
    ''' </summary>
    ''' <param name="pmrlstTable"></param>
    ''' <param name="pmvstrSchema"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MIntGetSchemaTable(ByRef pmrlstTable As System.Collections.Generic.List(Of String), Optional ByVal pmvstrSchema As String = "") As Integer Implements IclasslDBConnection.MIntGetSchemaTable

        Dim IntReturn As Integer = 0

        Dim cllIRISSQL As New InterSystems.Data.IRISClient.IRISCommand
        Dim cllIRISReader As InterSystems.Data.IRISClient.IRISDataReader

        Try
            cllIRISSQL.CommandText = "call %Library.SQLCatalog_SQLTables"
            cllIRISSQL.Connection = CllConnection
            cllIRISReader = cllIRISSQL.ExecuteReader()

        Catch ex As Exception

            cllIRISReader = Nothing

        End Try

        pmrlstTable.Clear()

        Dim strTableName As String

        If cllIRISReader IsNot Nothing Then
            Do Until cllIRISReader.Read = False

                strTableName = cllIRISReader(0).ToString

                'スキーマ名で始まる場合のみ取得
                If strTableName.StartsWith(pmvstrSchema & ".") = True Then
                    pmrlstTable.Add(strTableName)
                End If

            Loop

        End If

        Return csINTFunction_Ok

    End Function

#End Region

End Class