
Imports System.IO

Public Module basKarte

#Region "戻り値集"
    Public Const csINTFunction_Error As Integer = -1
    'データ（レコード）なし
    Public Const csINTFunction_NoRecord As Integer = -2
    'その他の例外
    Public Const csINTFunction_Exception As Integer = -3
    '重複データ（レコード）あり
    Public Const csINTFunction_ExistRecord As Integer = -4
    'キャンセル
    Public Const csINTFunction_Cancel As Integer = -5
    '関数正常
    Public Const csINTFunction_Ok As Integer = 0
    '関数正常（同時に終了）
    Public Const csINTFunction_End As Integer = 3
    '##S 浅野 新規追加エラー
    ''' <summary>ファイルがみつかりません</summary>
    Public Const csINTFunction_FileNotFound As Integer = -6
    ''' <summary>ディレクトリが見つかりません</summary>
    Public Const csINTFunction_DirectoryNotFound As Integer = -7
    ''' <summary>Xml読込エラー</summary>
    Public Const csINTFunction_XmlLoadError As Integer = -8
    ''' <summary>データがNull</summary>
    Public Const csINTFunction_DataIsNull As Integer = -9
    ''' <summary>値が範囲外です</summary>
    Public Const csINTFunction_OutOfRange As Integer = -10
    ''' <summary>対象外の処理です</summary>
    Public Const csINTFunction_NotSubject As Integer = -11
    ''' <summary>型が違います</summary>
    Public Const csINTFunction_DifferentType As Integer = -13
#End Region

#Region "ログイン系エラー"
    ''' <summary>有効期限切れ</summary>
    Public Const csINTFunction_Inactive As Integer = -100
    ''' <summary>利用者ログオンエラー</summary>
    Public Const csINTFunction_Invalid_LogonUser As Integer = -101
    ''' <summary>患者ログオン無効</summary>
    Public Const csINTFunction_Invalid_LogonPatient As Integer = -102
    ''' <summary>ログオン済み</summary>
    Public Const csINTFunction_Logged As Integer = -103
    ''' <summary>未ログオン</summary>
    Public Const csINTFunction_NotLogon As Integer = -104
#End Region

#Region "データベース系エラー"
    ''' <summary>接続先が見つかりません</summary>
    Public Const csINTFunction_ServerNotFound As Integer = -1000
    ''' <summary>接続処理に失敗しました</summary>
    Public Const csINTFunction_ConnectFailed As Integer = -1001
    ''' <summary>処理中のため切断できませんでした</summary>
    Public Const csINTFunction_Prosessing As Integer = -1002

    ''' <summary>ダウン情報を検知しました</summary>
    Public Const csINTFunction_ServerDown As Integer = -1010


    ''' <summary>Sqlの実行に失敗[ExecuteReader]</summary>
    Public Const csINTFunction_ExecuteReaderError As Integer = -1101
    ''' <summary>Sqlの実行に失敗[ExecuteNonQuery]</summary>
    Public Const csINTFunction_ExecuteNonQueryError As Integer = -1102

    ''' <summary>Insert文作成中に失敗しました</summary>
    Public Const csINTFunction_MakeInsertError As Integer = -1110
    ''' <summary>Update文作成中に失敗しました</summary>
    Public Const csINTFunction_MakeUpdateError As Integer = -1120

    ''' <summary>トランザクションの開始に失敗しました</summary>
    Public Const csINTFunction_BeginTransactionFailed As Integer = -1200
    ''' <summary>トランザクションはすでに開始されています</summary>
    Public Const csINTFunction_StartedTransaction As Integer = -1201
    ''' <summary>トランザクションは開始されていません</summary>
    Public Const csINTFunction_NothingTransaction As Integer = -1202

#End Region

#Region "メッセージレベル"
    Public Enum ENMMessageLevel As Integer
        ''' <summary>
        ''' エラー
        ''' </summary>
        ''' <remarks>致命的なアプリケーションエラーメッセージ</remarks>
        enmError = 10
        ''' <summary>
        ''' ワーニング
        ''' </summary>
        ''' <remarks>アプリケーション警告メッセージ</remarks>
        enmWarning = 11
        ''' <summary>
        ''' 情報
        ''' </summary>
        ''' <remarks>アプリケーション情報メッセージ</remarks>
        enmInformation = 12
        ''' <summary>
        ''' デバッグ用
        ''' </summary>
        ''' <remarks>デバッグ用メッセージ</remarks>
        enmDebugLog = 15
        ''' <summary>
        ''' 利用者ログオン
        ''' </summary>
        ''' <remarks></remarks>
        enmLogonUser = 20
        ''' <summary>
        ''' 利用者ログオフ
        ''' </summary>
        ''' <remarks></remarks>
        enmLogoffUser = 21
        ''' <summary>
        ''' 患者ログオン
        ''' </summary>
        ''' <remarks></remarks>
        enmLogonPatient = 22
        ''' <summary>
        ''' 患者ログオフ
        ''' </summary>
        ''' <remarks></remarks>
        enmLogoffPatient = 23
        ''' <summary>
        ''' カルテデータ出力
        ''' </summary>
        ''' <remarks>カルテ情報の出力メッセージ</remarks>
        enmExportData = 25
    End Enum
#End Region

#Region "文字列へのフォーマット"
    Public Const csSTRFormat_LongDate As String = "yyyy-MM-dd"
#End Region

#Region "VB6定数"
    ''' <summary>VB6でのCDate(0)</summary>
    Public Const csSTRVB6_CDate0 As String = "1899/12/30"
    ''' <summary>VB6でのCDate(0)</summary>
    Public Const csDATVB6_CDate0 As Date = #12/30/1899#
    ''' <summary>VB6でのTab文字</summary>
    Public Const csCHRVB6_vbTab As String = Microsoft.VisualBasic.ControlChars.Tab
    ''' <summary>VB6での改行文字</summary>
    Public Const csCHRVB6_vbCrLf As String = Microsoft.VisualBasic.ControlChars.CrLf
#End Region

#Region "VB.NET定数"
    '●エラー
    Public Const csLNGErrMax As Long = 65535
    'メソッドの呼出順が違います
    Public Const csLNGErr_MethodOrderMiss As Long = csLNGErrMax
    'プロパティの呼出順が違います
    Public Const csLNGErr_PropertyOrderMiss As Long = csLNGErrMax - 1&
    'パラメータに誤りがあります
    Public Const csLNGErr_NoMatchParameter As Long = csLNGErrMax - 2&
    '初期化されていないプロパティを取得しようとしました
    Public Const csLNGErr_GetNoInitializedProperty As Long = csLNGErrMax - 3&
    Public Const csSTRErr_MethodOrderMiss As String = "メソッドの呼出順が違います"
    Public Const csSTRErr_PropertyOrderMiss As String = "プロパティの呼出順が違います"
    Public Const csSTRErr_NoMatchParameter As String = "パラメータに誤りがあります"
    Public Const csSTRErr_GetNoInitializedProperty As String = "初期化されていないプロパティを取得しようとしました"

    '●共通／外来／入院
    Public Const csSTRInOutDivision_Common As String = "共通"
    Public Const csSTRInOutDivision_Out As String = "外来"
    Public Const csSTRInOutDivision_In As String = "入院"

    '●クラス名(常駐アプリ=参照設定必要なもの)
    '共通情報管理サーバ
    Public Const csSTRClassName_CommonServer As String = "CCCI1000.classpInterface"
    'ジョブ管理サーバ
    Public Const csSTRClassName_JobManageServer As String = "Ccjb1000.classpInterface"
    'マスタサーバ
    Public Const csSTRClassName_MasterManageServer As String = "CCMI1000.classpInterface"
    'ショートカット
    Public Const csSTRClassName_ShortCutStudio As String = "CCSC1000.classpInterface"

    '●プロセスＩＤ
    Public Const csSTRProcessId_CoreManager As String = "CoreManager" 'CoreManager

    '●システム管理情報設定ファイル名(VB6用)
    Public Const csSTRSystemDefFileNameVB6 As String = "SystemDef.env"

    '●システム管理情報設定ファイル名(VB.Net用)
    Public Const csSTRSystemDefFileName As String = "SystemDef.Config"
    '●ＰＦキー設定ファイル名
    Public Const csSTRPFKeyFileName As String = "PFKeyx"

    '●ＰＦキー設定最大数
    'ＰＦ１～ＰＦ１２
    Public Const csINTFKeyCommandMaxCount As Integer = 12

    '●ＰＦキー対応コマンド
    'ヘルプ
    Public Const csSTRPFKeyCommand_Help As String = "Help"
    '保存終了
    Public Const csSTRPFKeyCommand_Save As String = "Save"
    '印刷終了
    Public Const csSTRPFKeyCommand_PrintSave As String = "PrintSave"
    '終了
    Public Const csSTRPFKeyCommand_Exit As String = "Exit"
    'キャンセル終了
    Public Const csSTRPFKeyCommand_CancelExit As String = "CancelExit"
    'ツール
    Public Const csSTRPFKeyCommand_Tool As String = "Tool"
    '再検索
    Public Const csSTRPFKeyCommand_Research As String = "Research"
    '新規シート
    Public Const csSTRPFKeyCommand_NewSheet As String = "NewSheet"
    '検索条件
    Public Const csSTRPFKeyCommand_Condition As String = "Condition"
    '全科（検索）
    Public Const csSTRPFKeyCommand_AllSections As String = "AllSections"
    'セット
    Public Const csSTRPFKeyCommand_Set As String = "Set"
    'ツール一覧／ドキュメント切り替え
    Public Const csSTRPFKeyCommand_AllTool As String = "AllTool"
    'ステータスバー表示切り替え
    Public Const csSTRPFKeyCommand_StatusBar As String = "StatusBar"
    'ツールバー表示切り替え
    Public Const csSTRPFKeyCommand_ToolBar As String = "ToolBar"
    '前スクロール
    Public Const csSTRPFKeyCommand_Back As String = "Back"
    '次スクロール
    Public Const csSTRPFKeyCommand_Next As String = "Next"
    '印刷
    Public Const csSTRPFKeyCommand_Print As String = "Print"
    'クリア
    Public Const csSTRPFKeyCommand_Clear As String = "Clear"
    '別アプリ
    Public Const csSTRPFKeyCommand_Other As String = "Other"
    'アクティブ
    Public Const csSTRPFKeyCommand_Active As String = "Active"
    'パターン検索
    Public Const csSTRPFKeyCommand_SearchPattern As String = "SearchPattern"
    'ウィンドウレイアウト記憶
    Public Const csstrPFKeyCommand_MemoryLayout As String = "MemoryLayout"
    'その他追加予定

    '●シート権限種別
    'EGMAIN
#If 1 Then
    '権限なし
    Public Const csSTRNoRights As String = "0"
    '参照のみ
    Public Const csSTRViewOnly As String = "2"
    '更新可
    Public Const csSTREditRights As String = "4"
    '特権
    Public Const csSTRFullRights As String = "9"
#Else
'DRMAIN
'権限なし
Public Const csSTRNoRights   As String = "0"
'参照のみ
Public Const csSTRViewOnly   As String = "2"
'更新可
Public Const csSTREditRights As String = "4"
'特権
Public Const csSTRFullRights As String = "9"
#End If
    '権限無し
    Public Const csSTRAccessRights_No As String = "0"
    '確定保存、確認済みの参照のみ可
    Public Const csSTRAccessRights_ViewFixedOnly As String = "1"
    '参照のみ可
    Public Const csSTRAccessRights_ViewOnly As String = "2"
    '更新可（一時保存、未確認）
    Public Const csSTRAccessRights_Update As String = "3"
    '更新可（確定保存、確認済みの初回）
    Public Const csSTRAccessRights_UpdateFixed As String = "4"
    '更新可（確定保存、確認済みの修正）
    Public Const csSTRAccessRights_UpdateModifyFixed As String = "5"
    '特権
    Public Const csSTRAccessRights_Special As String = "9"

    '●辞書用
    '○辞書区分
    '個人
    Public Const csSTRShortCutDiv_User As String = "0"
    '科別
    Public Const csSTRShortCutDiv_Section As String = "1"
    '共通
    Public Const csSTRShortCutDiv_System As String = "2"
    '○辞書種別
    'セット
    Public Const csSTRShortCutKind_Set As String = "0"
    '文字列
    Public Const csSTRShortCutKind_String As String = "1"

    '●ＭＤＢファイル名
    '電子カルテ
    Public Const csSTRKarteMDBFileName As String = "NeoChart.mdb"
    '接続情報マスタ(=端末情報マスタ)
    Public Const csSTRTermInfoMDBFileName As String = "TermInfo.mdb"
    '辞書マスタ
    Public Const csSTRDictionaryMDBFileName As String = "SCStudio.mdb"

    '●次プロセスモード
    '終了
    Public Const csSTRProcessMode_End As String = "End"
    '次
    Public Const csSTRProcessMode_Next As String = "Next"
    '最初
    Public Const csSTRProcessMode_First As String = "First"
    'キャンセル
    Public Const csSTRProcessMode_Cancel As String = "Cancel"
    '再起動
    Public Const csSTRProcessMode_Retry As String = "Retry"
    '保存のみ
    Public Const csSTRProcessMode_SaveOnly As String = "SaveOnly"

    '●オーダ状態区分
    '未実施
    Public Const csSTROrderState_UnEnforcement As String = "0"
    '一部実施済み
    Public Const csSTROrderState_PartsEnforcement As String = "5"
    '実施済み
    Public Const csSTROrderState_Enforced As String = "9"
    '削除
    Public Const csSTROrderState_Delete As String = "D"
    '中止
    Public Const csSTROrderState_Stop As String = "S"
    '止め
    Public Const csSTROrderState_Pause As String = "P"

    '●依頼／実施区分
    '依頼
    Public Const csSTRSheetDiv_Request As String = "1"
    '実施
    Public Const csSTRSheetDiv_Execute As String = "2"

    '●辞書キー
    '変換キー
    Public Const csINTDictionaryKey As Integer = &H1C

    '●辞書検索ウィンドウ表示モード
    '検索
    Public Const csINTDictionaryWindow_Search As Integer = 0
    '削除
    Public Const csINTDictionaryWindow_Delete As Integer = 1

    '●ジョブ管理用
    '○ジョブ種別
    '検索１
    Public Const csSTRJob_JobKind_Search1 As String = "0"
    '検索２
    Public Const csSTRJob_JobKind_Search2 As String = "1"
    '検索３
    Public Const csSTRJob_JobKind_Search3 As String = "2"
    '更新１
    Public Const csSTRJob_JobKind_Update1 As String = "3"
    '更新２
    Public Const csSTRJob_JobKind_Update2 As String = "4"
    'ファイルコピー１
    Public Const csSTRJob_JobKind_FileCopy1 As String = "5"
    'ファイルコピー２
    Public Const csSTRJob_JobKind_FileCopy2 As String = "6"
    'ファイル削除
    Public Const csSTRJob_JobKind_Fieldelete As String = "7"
    '○優先順位
    '低レベル
    Public Const csSTRJob_PriorityDiv_Low As String = "Low"
    '通常レベル
    Public Const csSTRJob_PriorityDiv_Normal As String = "Normal"
    '高レベル
    Public Const csSTRJob_PriorityDiv_High As String = "High"
    'リアルタイム
    Public Const csSTRJob_PriorityDiv_Real As String = "Real"
    '○ジョブ状況
    '処理待ち
    Public Const csINTJob_JobState_Waiting As Integer = 0
    '処理中
    Public Const csINTJob_JobState_Handling As Integer = 1
    '処理済
    Public Const csINTJob_JobState_Tasked As Integer = 2
    'ジャーナルデータ区分
    'テキスト
    Public Const csSTRJnlDataDiv_Text As String = "0"
    'ファイルパス
    Public Const csSTRJnlDataDiv_FilePath As String = "1"

    '●データベースサーバ用
    '○サーバタイプ
    'Ａ系
    Public Const csSTRServerType_A As String = "A"
    'Ｂ系
    Public Const csSTRServerType_B As String = "B"
    '○ジャーナル区分
    '削除以外
    Public Const csSTRJnlDiv_ExceptDelete As String = "Undelete"
    '挿入
    Public Const csSTRJnlDiv_Insert As String = "New"
    '更新
    Public Const csSTRJnlDiv_Update As String = "Edit"
    '削除
    Public Const csSTRJnlDiv_Delete As String = "Delete"
    '○ジャーナル継続フラグ
    '継続なし
    Public Const csSTRJnlContinueFlg_End As String = "0"
    '継続あり
    Public Const csSTRJnlContinueFlg_Continue As String = "1"
    'データ継続あり
    Public Const csSTRJnlContinueFlg_DataContinue As String = "2"
    '○ジャーナルデータタイプ
    'テキスト
    Public Const csSTRJnlDataType_Text As String = "1"
    'バイナリ
    Public Const csSTRJnlDataType_Binary As String = "2"
    '○データタイプ
    '実データ
    Public Const csSTRJnlXml_DataType_Data As String = "DATA"
    'ファイル
    Public Const csSTRJnlXml_DataType_File As String = "FILE"
    '○チャンクタイプ
    '６４ＫＢ未満のテキスト
    Public Const csSTRJnlXml_ChunkType_Value As String = "VALUE"
    '６４ＫＢ以上のテキスト
    Public Const csSTRJnlXml_ChunkType_ChunkText As String = "CHUNKTEXT"
    'バイナリ
    Public Const csSTRJnlXml_ChunkType_ChunkByte As String = "CHUNKBYTE"
    '○チャンクサイズ
    'チャンク不要バイト数
    Public Const csLNGJnlXml_ChunkSize As Long = 65280
    '○更新エラー区分
    Public Const csLNGUpdate_OK As Long = 0& 'Ａ系Ｂ系ともに成功
    Public Const csLNGUpdate_Error As Long = -1& 'Ａ系Ｂ系ともに失敗
    Public Const csLNGUpdate_TypeA_Error As Long = -2& 'Ａ系のみ更新失敗
    Public Const csLNGUpdate_TypeB_Error As Long = -3& 'Ｂ系のみ更新失敗
    Public Const csLNGUpdate_Skip As Long = -10& 'スキップ属性により更新成功

    'プロセスタイプ
    Public Const csSTRProcessType_Main As String = "Main" 'メイン
    Public Const csSTRProcessType_Sub As String = "Sub" 'サブ
    Public Const csSTRProcessType_Sheet As String = "Sheet" 'シート
    Public Const csSTRProcessType_Tool As String = "Tool" 'ツール
    'プロセス動作
    Public Const csSTRAction_Create As String = "Create" '作成（対CoreManager専用）
    Public Const csSTRAction_Terminate As String = "Terminate" '破棄（対CoreManager専用）
    Public Const csSTRAction_TerminateAndCloseChildlen As String = "TerminateAndCloseChildlen" '破棄＆子プロセス終了（対CoreManager専用）
    Public Const csSTRAction_Open As String = "Open" '起動
    Public Const csSTRAction_Next As String = "Next" '次プロセスへ（対CoreManager専用）
    Public Const csSTRAction_End As String = "End" '終了通知（対CoreManager専用）
    Public Const csSTRAction_Close As String = "Close" '終了依頼
    Public Const csSTRAction_EndChild As String = "EndChild" '子プロセス終了通知
    Public Const csSTRAction_Recovery As String = "Recovery" '状態復旧
    Public Const csSTRAction_Alive As String = "Alive" '生存確認
    Public Const csSTRAction_Show As String = "Show" '表示
    Public Const csSTRAction_Hide As String = "Hide" '非表示
    Public Const csSTRAction_Active As String = "Active" '前面表示
    Public Const csSTRAction_ChangeStatus As String = "ChangeStatus" 'ステータス変更
    Public Const csSTRAction_Complete As String = "Complete" '完了
    Public Const csSTRAction_Completed As String = "Completed" '全プロセス起動完了
    Public Const csSTRAction_ToolClose As String = "ToolClose" 'ツール終了
    Public Const csSTRAction_ToolActive As String = "ToolActive" 'ツールアクティブ
    Public Const csSTRAction_WatchProcess As String = "WatchProcess" 'プロセス監視
    Public Const csSTRAction_Created As String = "Created" '作成
    Public Const csSTRAction_Terminated As String = "Terminated" '解放
    Public Const csSTRAction_AutoClose As String = "AutoClose" '自動終了
    Public Const csSTRAction_Shortcut As String = "Shortcut"
    '親オブジェクトが患者選の場合、カルテ起動依頼のパラメータ
    Public Const csSTRAction_OpenKarte As String = "OpenKarte"
    '親オブジェクトがモニタの場合、伝票詳細画面起動依頼のパラメータ
    Public Const csSTRAction_OpenOrderDetail As String = "OpenOrderDetail"
    Public Const csSTRAction_RefreshPatient As String = "RefreshPatient" '患者情報再読み込み

    '●データ値
    '日付データ値
    Public Const csDATValue_Max As Date = #12/31/9999# '日付最大値
    Public Const csDATValue_Minimum As Date = #1/1/1900# '日付最小値


    '診療科／病棟別レイアウトファイル名
    Public Const csSTRMedicalDepartmentLayout As String = "MedicalDepartmentLayout.txt" '診療科レイアウトファイル名
    Public Const csSTRMedicalWardLayout As String = "MedicalWardLayout.txt"    '病棟レイアウトファイル名

    Public Const csSTRExecuteMode_HomeCare As String = "HomeCare"

    Public Const csSTRExecuteDiv_Always As String = "0"     ' 常に起動可能
    Public Const csSTRExecuteDiv_NormalOnly As String = "1"     ' 通常環境時のみ起動可能
    Public Const csSTRExecuteDiv_HomeCareOnly As String = "2"     ' 往診環境時のみ起動可能

    Public Const csSTRAction_ChangeParent As String = "ChangeParent" '親プロセス変更（対CoreManager専用）

    Public Function FSTrGetConfigString(ByVal pmvstrConfigPath As String, ByVal pmvstrSection As String, ByVal pmvstrKey As String) As String
        ''FSTRGetConfigString(StrConfigPath, "ログ管理情報", "保持日数"))
        Dim strStringValue As String = ""

        Dim docConfigXml As New System.Xml.XmlDocument

        Dim nodSectionNode As System.Xml.XmlNode
        Dim nodKeyNode As System.Xml.XmlNode

        Dim strConfigXml As String
        Dim srdStreamReader As System.IO.StreamReader

        Dim strRegistlatedName As String = ""

        Try
            srdStreamReader = IO.File.OpenText(pmvstrConfigPath)
            strConfigXml = srdStreamReader.ReadToEnd

            srdStreamReader.Close()

            'CONFIGXMLを読み取る
            docConfigXml.LoadXml(strConfigXml)

            'セクションノードを設定
            nodSectionNode = docConfigXml.SelectSingleNode("/configuration/section[@name= '" & pmvstrSection & "']")

            nodKeyNode = nodSectionNode.SelectSingleNode("key[@name='" & pmvstrKey & "']")

            strStringValue = nodKeyNode.Attributes("value").Value

        Catch ex As Exception

            Return ""

        End Try

        Return strStringValue

    End Function

    'レコード比較ツール用
    ''' <summary>
    ''' フィールド名 テーブルタイプ
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csSTRFieldName_TableType As String = "TABLE_TYPE"
    ''' <summary>
    ''' フィールド名 テーブル名
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csSTRFieldName_TableName As String = "TABLE_NAME"
    ''' <summary>
    ''' フィールド名 列名
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csSTRFieldName_ColumnName As String = "COLUMN_NAME"
    Public Const csSTRFieldName_OrdinalPosition As String = "ORDINAL_POSITION"
    Public Const csSTRFieldName_DifferenceStatus As String = "DIFFERENCE_STATUS"
    Public Const csSTRFieldName_Id As String = "ID"
    ''' <summary>
    ''' 差分判定ステータス
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csSTRDifferenceStatus_Match As String = "0"
    Public Const csSTRDifferenceStatus_Difference As String = "1"
    Public Const csSTRDifferenceStatus_Nothing As String = "9"
    ''' <summary>
    ''' テーブルタイプ テーブル
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csSTrTableType_Table As String = "TABLE"
    ''' <summary>
    ''' デフォルト有効時間
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csINtValidHour_Default As Integer = 12
    ''' <summary>
    ''' デフォルトデバッグモード
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csBLnDebugMode_Default As Boolean = False
    ''' <summary>
    ''' エンコード　shift_jis
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csSTrEncoding_ShiftJis As String = "shift_jis"
    ''' <summary>
    ''' フォーマット　yyyyMMddHHmmss
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csSTrFormat_Full_NumberOnly As String = "yyyyMMddHHmmss"
    ''' <summary>
    ''' 読み取り専用ステータス
    ''' </summary>
    ''' <remarks></remarks>
    Public Const csINtReadOnly_Status_Stop As Integer = 0       '停止
    Public Const csINtReadOnly_Status_Changing As Integer = 1   '変更中
    Public Const csINtReadOnly_Status_ReadOnly As Integer = 2   '設定済み

    '##S EMC-1012-051 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    Public Const csSTrComparisonTarget_PrimaryKey As String = "Primary"
    Public Const csSTrComparisonTarget_CustomKey As String = "Custom"
    Public Const csSTrComparisonTarget_NoSetting As String = "NoKey"
    '##E EMC-1012-051

#End Region

#Region "MessageBox"
    Public Const csSTrMessageBox_Caption As String = "MDB比較ツール"
    '正常終了
    Public Const csSTrMessageBox_Ok_Title As String = "正常終了"
    Public Const csSTrMessageBox_Ok_Message As String = "正常終了しました。"
    'レコードなし
    Public Const csSTrMessageBox_NoRecord_Title As String = "レコードなし"
    Public Const csSTrMessageBox_NoRecord_Message As String = "対象のレコードが存在しませんでした。"
    '処理済み
    Public Const csSTrMessageBox_End_Title As String = "処理済み"
    Public Const csSTrMessageBox_End_Message As String = "既に処理が完了しています。"
    '例外
    Public Const csSTrMessageBox_Exception_Title As String = "異常終了"
    Public Const csSTrMessageBox_Exception_Message As String = "異常終了しました。" & vbCrLf & "以下の内容を管理者へご連絡ください。" & vbCrLf & "----------"
#End Region

#Region "色"
    '背景色
    Public ReadOnly CLlBackColor_Default As Color = Color.White
    Public ReadOnly CLlBackColor_Nothing As Color = Color.LightBlue
    Public ReadOnly CLlBackColor_Difference As Color = Color.LightGreen
    Public ReadOnly CLlBackColor_FullwidthSpace As Color = Color.Plum
    Public ReadOnly CLlBackColor_HalfwidthSpace As Color = Color.LightBlue
    Public ReadOnly CLlBackColor_WaitButton As Color = Color.DarkCyan
    Public ReadOnly CLlBackColor_DefaultButton As Color = SystemColors.Control
    '##S EMC-1012-052 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    Public ReadOnly CLlBackColor_NoPrimaryKey As Color = Color.Yellow
    '##E EMC-1012-052
    '文字色
    Public ReadOnly CLlForeColor_Default As Color = Color.Black
    Public ReadOnly CLlForeColor_Difference As Color = Color.Red
    '##S EMC-1012-053 2024/01/29 MF)花村(障害修正:MDB比較ツールの主キーがないものの比較対応について)
    Public ReadOnly CLlForeColor_NoPrimaryKey As Color = Color.DarkGoldenrod
    '##E EMC-1012-053
    'ヘッダ色
    Public ReadOnly CLlHeaderColor_Default As Color = Color.LightGray
    Public ReadOnly CLlHeaderColor_PrimaryKey As Color = Color.Gold
    Public ReadOnly CLlHeaderColor_DifferenceColumn As Color = Color.Red
    '罫線
    Public ReadOnly CLlBorderColor_Default As Color = Color.Black
#End Region

#Region "メソッド"
    ''' <summary>
    ''' 通知メッセージ表示処理
    ''' </summary>
    ''' <param name="pmvstrMessage">メッセージ</param>
    ''' <param name="pmovstrSupplement">補足</param>
    ''' <remarks></remarks>
    Public Sub MSUbDisplayInformationMessage(
                        ByVal pmvstrMessage As String,
                        Optional ByVal pmovstrSupplement As String = vbNullString
                            )

        Dim strMessage As String = pmvstrMessage
        Dim msgbButtons As MessageBoxButtons = MessageBoxButtons.OK
        Dim msgbIcon As MessageBoxIcon = MessageBoxIcon.Information

        '補足が存在する場合、メッセージに追加する
        If pmovstrSupplement <> vbNullString Then
            strMessage &= vbCrLf & pmovstrSupplement
        End If

        'メッセージボックス表示
        Call MessageBox.Show(strMessage, csSTrMessageBox_Caption, msgbButtons, msgbIcon)

    End Sub

    ''' <summary>
    ''' 正常終了メッセージ表示処理
    ''' </summary>
    ''' <param name="pmvstrProsessName">処理名</param>
    ''' <remarks></remarks>
    Public Sub MSUbDisplayOkMessage(ByVal pmvstrProsessName As String)

        Dim strMessage As String = MStrGetMessage(pmvstrProsessName, csSTrMessageBox_Ok_Message)
        Dim msgbButtons As MessageBoxButtons = MessageBoxButtons.OK
        Dim msgbIcon As MessageBoxIcon = MessageBoxIcon.Information

        'メッセージボックス表示
        Call MessageBox.Show(strMessage, csSTrMessageBox_Caption, msgbButtons, msgbIcon)

    End Sub

    ''' <summary>
    ''' レコードなしメッセージ表示処理
    ''' </summary>
    ''' <param name="pmvstrProsessName">処理名</param>
    ''' <remarks></remarks>
    Public Sub MSUbDisplayNoRecordMessage(ByVal pmvstrProsessName As String)

        Dim strMessage As String = MStrGetMessage(pmvstrProsessName, csSTrMessageBox_NoRecord_Message)
        Dim msgbButtons As MessageBoxButtons = MessageBoxButtons.OK
        Dim msgbIcon As MessageBoxIcon = MessageBoxIcon.Exclamation

        'メッセージボックス表示
        Call MessageBox.Show(strMessage, csSTrMessageBox_Caption, msgbButtons, msgbIcon)

    End Sub

    ''' <summary>
    ''' 処理済みメッセージ表示処理
    ''' </summary>
    ''' <param name="pmvstrProsessName">処理名</param>
    ''' <remarks></remarks>
    Public Sub MSUbDisplayEndMessage(ByVal pmvstrProsessName As String)

        Dim strMessage As String = MStrGetMessage(pmvstrProsessName, csSTrMessageBox_End_Message)
        Dim msgbButtons As MessageBoxButtons = MessageBoxButtons.OK
        Dim msgbIcon As MessageBoxIcon = MessageBoxIcon.Question

        'メッセージボックス表示
        Call MessageBox.Show(strMessage, csSTrMessageBox_Caption, msgbButtons, msgbIcon)

    End Sub

    ''' <summary>
    ''' 例外メッセージ表示処理
    ''' </summary>
    ''' <param name="pmvexEx">例外</param>
    ''' <remarks></remarks>
    Public Sub MSUbDisplayExceptionMessage(ByVal pmvexEx As Exception)

        Dim strMessage As String = csSTrMessageBox_Exception_Message & pmvexEx.Message
        Dim msgbButtons As MessageBoxButtons = MessageBoxButtons.OK
        Dim msgbIcon As MessageBoxIcon = MessageBoxIcon.Error

        'メッセージボックス表示
        Call MessageBox.Show(strMessage, csSTrMessageBox_Caption, msgbButtons, msgbIcon)

    End Sub

    ''' <summary>
    ''' メッセージ取得処理
    ''' </summary>
    ''' <param name="pmvstrProsessName">処理名</param>
    ''' <param name="pmvstrMessage">メッセージ</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function MStrGetMessage(
                        ByVal pmvstrProsessName As String,
                        ByVal pmvstrMessage As String
                            ) As String
        Return "【" & pmvstrProsessName & "】" & vbCrLf & pmvstrMessage
    End Function

    ''' <summary>
    ''' フォルダ作成処理
    ''' </summary>
    ''' <param name="pmvstrFolderPath">フォルダフルパス</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MINtCreateFolder(ByVal pmvstrFolderPath As String) As Integer

        Try
            '出力フォルダ確認
            If Directory.Exists(pmvstrFolderPath) = False Then
                '存在しない場合

                'フォルダ作成
                Call Directory.CreateDirectory(pmvstrFolderPath)
            End If
        Catch ex As Exception

            Throw
        End Try

        '正常終了
        Return csINTFunction_Ok
    End Function
#End Region

End Module
