
Imports InterSystems.Data.IRISClient

Public Interface IclasslDBConnection

#Region "接続関連"


    ''' <summary>
    ''' コネクション -プロパティ
    ''' </summary>
    ''' <value>System.Data.Odbc.OdbcConnection</value>
    ''' <returns></returns>
    ReadOnly Property PCLlConnection() As Data.IDbConnection

    ''' <summary>
    ''' 接続
    ''' </summary>
    ''' <param name="pmvstrConnectstinrg">接続文字列</param>
    ''' <returns></returns>
    ''' <remarks>受け取った接続文字列で接続する</remarks>
    Function MINtConnect(ByVal pmvstrConnectstinrg As String, ByVal pmvstrParam As String, Optional ByRef pmvErrorMessage As String = "") As Integer


    ''' <summary>
    ''' 接続解除
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks>接続を強制的に解除する</remarks>
    Function MINtDisConnect() As Integer

#End Region

#Region "イベント"
    ''' <summary>
    ''' メッセージ送信イベント
    ''' </summary>
    ''' <param name="pmvstrMessage"></param>
    ''' <param name="pmovIntStatue"></param>
    ''' <param name="pmovintUpdateMode"></param>
    ''' <remarks></remarks>
    Event SendMessage(ByVal pmvstrMessage As String, ByVal pmovIntStatue As Integer, ByVal pmovintUpdateMode As Integer)

    ''' <summary>
    ''' メッセージイベント呼び出し
    ''' </summary>
    ''' <remarks></remarks>
    Sub MSubSendMessege(ByVal pmvstrMessage As String, Optional ByVal pmovIntStatue As Integer = 0, Optional ByVal pmovintUpdateMode As Integer = 0)
#End Region

#Region "プロパティ"
    ''' <summary>
    ''' 接続状態
    ''' </summary>
    ReadOnly Property PENmConnectionState As System.Data.ConnectionState
#End Region

#Region "テーブル操作"

    ''' <summary>
    ''' テーブルを作成
    ''' </summary>
    ''' <param name="pmvcllTableInfo">テーブル情報</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntCreateTable(ByVal pmvcllTableInfo As classlTableInfo) As Integer

    ''' <summary>
    ''' スキーマ情報取得
    ''' </summary>
    ''' <param name="pmvstrSchemadata"></param>
    ''' <param name="pmvstrtablename"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MDtaGetSchemaData(ByVal pmvstrSchemadata As String, ByVal pmvstrtablename As String) As DataTable

    ''' <summary>
    ''' スキーマ情報取得
    ''' </summary>
    ''' <param name="pmvstrSchemadata"></param>
    ''' <param name="pmvstrParameter"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MDtaGetSchemaData(ByVal pmvstrSchemadata As String, ByVal pmvstrParameter As String()) As DataTable

    ''' <summary>
    ''' テーブルの値を更新
    ''' </summary>
    ''' <param name="pmvstrTableName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntUpdateTable(ByVal pmvstrTableName As String, ByVal pmvdtrTargetData As IDataReader, ByVal pmvcllTableInfo As classlTableInfo) As Integer

    ''' <summary>
    ''' テーブル内の全データ削除
    ''' </summary>
    ''' <param name="pmvstrTableName">対象のテーブル</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntTrancuteTable(ByVal pmvstrTableName As String) As Integer

    ''' <summary>
    ''' テーブルが存在するか確認する
    ''' </summary>
    ''' <param name="pmvstrTable"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntCheckTableExist(ByVal pmvstrTable As String) As Integer

    ''' <summary>
    ''' テーブル一覧の取得
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntGetSchemaTable(ByRef pmrlstTable As List(Of String), Optional ByVal pmvstrSchema As String = "") As Integer

    ''' <summary>
    ''' 予約語一覧の取得
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntGetRserveWord(ByRef pmrlstReserveWords As List(Of String), Optional ByVal pmvstrSchema As String = "") As Integer

    ''' <summary>
    ''' スキーマ一覧の取得
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntGetSchema(ByRef pmrlstSchema As List(Of String)) As Integer

    ''' <summary>
    ''' SQL発行（結果データ取得あり）
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmrdtrReader"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmvobjTransaction"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntExcuteQuery(ByVal pmvstrSQL As String, ByRef pmrdtrReader As IDataReader, Optional ByRef pmorstrErrorMessage As String = "", Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default, Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer

    ''' <summary>
    ''' SQL発行（結果データ取得あり）
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmrdtrReader"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmvobjTransaction"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntExcuteQuery(ByVal pmvstrSQL As String, ByRef pmrdtrReader As IDataReader, ByVal pmvlstparam As List(Of System.Data.IDataParameter), Optional ByRef pmorstrErrorMessage As String = "", Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default, Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer

    ''' <summary>
    ''' SQL発行（結果データ取得なし）
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmovCommandBehavior"></param>
    ''' <param name="pmvobjTransaction"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntExcuteNonQuery(ByVal pmvstrSQL As String, Optional ByRef pmorstrErrorMessage As String = "", Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default, Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer

    ''' <summary>
    ''' SQL発行（結果データ取得なし）
    ''' </summary>
    ''' <param name="pmvstrSQL"></param>
    ''' <param name="pmorstrErrorMessage"></param>
    ''' <param name="pmovCommandBehavior"></param>
    ''' <param name="pmvobjTransaction"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntExcuteNonQuery(ByVal pmvstrSQL As String, ByVal pmvlstparam As List(Of System.Data.IDataParameter), Optional ByRef pmorstrErrorMessage As String = "", Optional ByVal pmovCommandBehavior As System.Data.CommandBehavior = System.Data.CommandBehavior.Default, Optional ByVal pmvobjTransaction As Data.IDbTransaction = Nothing) As Integer


    ''' <summary>
    ''' テーブル情報を取得
    ''' </summary>
    ''' <param name="pmvStrTableName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MCLlGetTableInfo(ByVal pmvStrSchemaName As String, ByVal pmvStrTableName As String) As classlTableInfo

    ''' <summary>
    ''' テーブルのINDEX情報を取得する
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntGetINDEXInfo(ByRef pmrcllTableInfo As classlTableInfo) As Integer

    ''' <summary>
    ''' テーブルのINDEX情報を取得する
    ''' </summary>
    ''' <param name="pmvstrTableName"></param>
    ''' <param name="pmrdicIndexInfo"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntGetINDEXInfo(ByVal pmvstrTableName As String,
                                ByRef pmrdicIndexInfo As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String)))
                                 ) As Integer

    ''' <summary>
    ''' カラム情報取得
    ''' </summary>
    ''' <param name="pmvcllTableInfo"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntGetColumnInfo(ByRef pmrcllTableInfo As classlTableInfo) As Integer

    ''' <summary>
    ''' PrimaryKey情報取得
    ''' </summary>
    ''' <param name="pmvcllTableInfo"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Function MIntGetPrimaryKeyInfo(ByRef pmrcllTableInfo As classlTableInfo) As Integer

#End Region

End Interface