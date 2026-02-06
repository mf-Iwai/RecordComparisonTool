Public Class frmConnectionPanel


    'DB接続（Iris）
    Public Property PCLlIris As classlDBConnection_Iris

    ''' <summary>
    ''' 接続区分
    ''' </summary>
    ''' <remarks>Export or Import</remarks>
    Public Property PSTrDivision As String

    ''' <summary>
    ''' 現在選択されている接続状態を返す
    ''' </summary>
    Public ReadOnly Property PBLnConnected As Boolean
        Get

            Dim blnFlg As Boolean = False

            Select Case PSTrActiveConnction
                Case "IRIS"
                    If PCLlIris.PCLlConnection.State = ConnectionState.Open Then
                        blnFlg = True
                    End If
                Case Else

            End Select
            Return blnFlg
        End Get
    End Property

    ''' <summary>
    ''' 対象テーブル
    ''' </summary>
    Public Property PSTrTargetTable As String

    ''' <summary>
    ''' 対象スキーマ
    ''' </summary>
    Public Property PSTrTargetSchema As String

    ''' <summary>
    ''' 現在有効になっている接続
    ''' </summary>
    Public Property PSTrActiveConnction As String

    ''' <summary>
    ''' 現在有効になっている接続先サーバーIP
    ''' </summary>
    Public Property PSTrActiveConnectionServer As String

#Region "モジュール間連携イベント"

    'メッセージ送信イベント
    Public Event SendMessage(ByVal pmvstrMessage As String, ByVal pmovIntStatue As Integer, ByVal pmovintUpdateMode As Integer)

    ''' <summary>
    ''' メッセージイベント呼び出し
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSendMessege(ByVal pmvstrMessage As String, Optional ByVal pmovIntStatue As Integer = 0, Optional ByVal pmovintUpdateMode As Integer = 0)
        RaiseEvent SendMessage(pmvstrMessage, pmovIntStatue, pmovintUpdateMode)
    End Sub

    'イベント情報送信イベント
    Public Event SendEventInfo(ByVal pmvstrDivision As String, ByVal pmvstrConnection As String, ByVal pmvstrAction As String, ByVal pmvstrEventType As String)

    ''' <summary>
    ''' イベント情報送信イベント呼び出し
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MSubSendEventInfo(ByVal pmvstrDivision As String, ByVal pmvstrConnection As String, ByVal pmvstrAction As String, Optional ByVal pmvstrEventType As String = "")
        RaiseEvent SendEventInfo(pmvstrDivision, pmvstrConnection, pmvstrAction, pmvstrEventType)
    End Sub

#End Region

    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()
        ' InitializeComponent() 呼び出しの後で初期化を追加します。

        'Dim intReturn As Integer

        'DB接続のインスタンス作成
        PCLlIris = New classlDBConnection_Iris

        '対象テーブル
        PSTrTargetTable = ""
        '対象スキーマ
        PSTrTargetSchema = ""

        'フォーム上のコントロール許可を再設定
        'intReturn = MintCordinateFormState()

    End Sub
#Region "共用"

    ''' <summary>
    ''' フォーム上の各コントロールの有効無効を再設定する
    ''' </summary>
    Public Function MIntCordinateFormState() As Integer

        Select Case PSTrActiveConnction
            Case "IRIS"

                'IRISが接続されているとき
                If PCLlIris.PENmConnectionState = ConnectionState.Open Then

                    If cmbTableList_IRIS.SelectedItem Is Nothing Then
                        'PSTrTargetTable = ""
                    Else
                        'PSTrTargetTable = cmbTableList_Cache.SelectedItem.ToString
                    End If

                    cmdSelectConnectionIRIS.Enabled = False
                    cmdDisConnectIRIS.Enabled = True

                    cmbTableList_IRIS.Enabled = True
                    cmbSchemaList_IRIS.Enabled = True
                Else

                    PSTrTargetTable = ""

                    cmdSelectConnectionIRIS.Enabled = True
                    cmdDisConnectIRIS.Enabled = False

                    cmbTableList_IRIS.Enabled = False
                    cmbSchemaList_IRIS.Enabled = False

                End If
        End Select

        'Application.DoEvents()
        Me.Refresh()
        Return csINTFunction_Ok

    End Function

#End Region

#Region "IRIS用"

    ''' <summary>
    ''' IRIS接続選択_クリック
    ''' </summary>
    Private Sub cmdSelectConnectionIRIS_Click(sender As Object, e As EventArgs) Handles cmdSelectConnectionIRIS.Click

        Dim frmConnectselect As New frmSelectConnection

        Dim intReturn As Integer

        Dim strStringsplit() As String
        Dim intCounter As Integer
        Dim strEditParameter As String
        Dim strConnectString As String = ""

        Dim strErrorMessage As String = ""

        '環境設定ファイル名フルパス
        Dim uriPath = New Uri(uriString:=Reflection.Assembly.GetExecutingAssembly.CodeBase)
        Dim strAppPath As String = IO.Path.GetDirectoryName(uriPath.LocalPath)
        Dim strConfigFilePath As String = strAppPath & "\" & Me.GetType.Assembly.GetName.Name & ".config"

        Try

            intReturn = csINTFunction_Error
            While intReturn <> csINTFunction_Ok

                '接続設定画面を開く
                intReturn = frmConnectselect.MIntOpen(strConnectString, strConfigFilePath)

                If intReturn = csINTFunction_Cancel Then
                    Exit While
                Else

                    Dim strSectionName = strConnectString.Substring(0, strConnectString.IndexOf("]") + 1)
                    strSectionName = strSectionName.Replace("[", "")
                    strSectionName = strSectionName.Replace("]", "")

                    strConnectString = strConnectString.Remove(0, strConnectString.IndexOf("]") + 1)

                    'IRIS接続
                    intReturn = PCLlIris.MINtConnect(strConnectString, "", strErrorMessage)

                    'IRIS接続がうまくいったときに画面更新
                    If intReturn = csINTFunction_Ok Then

                        'IRIS接続情報ラベルの情報を更新
                        strStringsplit = strConnectString.Split(CType(";", Char))

                        For intCounter = 0 To strStringsplit.Length - 1

                            strEditParameter = strStringsplit(intCounter)

                            If strEditParameter.Contains("Server") = True Then
                                lblIRISServer.Text = "Server        :" & strEditParameter.Substring(strEditParameter.IndexOf("=") + 1)
                            End If
                            If strEditParameter.Contains("Port") = True Then
                                lblIRISPort.Text = "Port           :" & strEditParameter.Substring(strEditParameter.IndexOf("=") + 1)
                            End If
                            If strEditParameter.Contains("Namespace") = True Then
                                lblIRISNameSpace.Text = "NameSpace :" & strEditParameter.Substring(strEditParameter.IndexOf("=") + 1)
                            End If
                            If strEditParameter.Contains("USER ID") = True Then
                                lblIRISUser.Text = "USER ID      :" & strEditParameter.Substring(strEditParameter.IndexOf("=") + 1)
                            End If
                        Next

                        ''スキーマコンボボックスを設定
                        intReturn = MIntSetSchemaBoxIRIS(strSectionName)
                        If intReturn = csINTFunction_Ok Then
                            '接続先サーバ名を設定
                            PSTrActiveConnectionServer = strStringsplit(0).Replace("Server", "").Replace("=", "").Trim()

                            'Call MSubSendMessege("IRIS接続成功" & Environment.NewLine & lblIRISServer.Text & Environment.NewLine & lblIRISPort.Text & Environment.NewLine & lblIRISNameSpace.Text, 0, 1)
                            ''接続を通知
                            'MSubSendEventInfo(PSTrDivision, "IRIS", "CONNECT")

                        Else
                            intReturn = PCLlIris.MINtDisConnect

                            'Call MSubSendMessege("IRIS接続失敗", IntReturn)
                            ''接続解除を通知
                            'MSubSendEventInfo(PSTrDivision, "IRIS", "DISCONNECT")

                        End If
                    Else

                        'Call MSubSendMessege("IRIS接続失敗", IntReturn)
                        ''接続解除を通知
                        'MSubSendEventInfo(PSTrDivision, "IRIS", "DISCONNECT")

                    End If

                End If

            End While

        Catch ex As Exception

            'Call MSubSendMessege(strErrorMessage.ToString, csINTFunction_Error)
            ''接続解除を通知
            'MSubSendEventInfo(PSTrDivision, "IRIS", "DISCONNECT")

            intReturn = PCLlIris.MINtDisConnect
        End Try

        'フォーム上のコントロール許可を再設定
        intReturn = MIntCordinateFormState()
        'MSubSendEventInfo(PSTrDivision, "IRIS", "CordinateFormState")
    End Sub

    ''' <summary>
    ''' IRIS接続解除_クリック
    ''' </summary>
    Private Sub cmdDisConnectIRIS_Click(sender As Object, e As EventArgs) Handles cmdDisConnectIRIS.Click
        Dim intReturn As Integer = csINTFunction_Ok
        MIntDisconnect_IRIS()
    End Sub


    ''' <summary>
    ''' IRIS接続解除処理
    ''' </summary>
    Private Function MIntDisconnect_IRIS() As Integer

        Dim intReturn As Integer = csINTFunction_Ok
        Try

            'IRIS接続解除処理
            intReturn = PCLlIris.MINtDisConnect

            If intReturn <> csINTFunction_Ok Then

                'Call MSubSendMessege("IRIS解除失敗", intReturn)
            Else
                '接続先サーバ名をリセット
                PSTrActiveConnectionServer = ""

                'Call MSubSendMessege("IRIS接続を解除しました", 0, 1)
                'スキーマ選択コマンドボックスの中身を消去
                cmbSchemaList_IRIS.Items.Clear()
                cmbSchemaList_IRIS.Text = ""

                cmbTableList_IRIS.Items.Clear()
                cmbTableList_IRIS.Text = ""

                '接続情報を削除
                lblIRISServer.Text = "Server        :"
                lblIRISPort.Text = "Port           :"
                lblIRISNameSpace.Text = "NameSpace :"
                lblIRISUser.Text = "USER ID      :"

            End If

        Catch ex As Exception

            'Call MSubSendMessege("IRIS解除失敗", csINTFunction_Error)

        End Try

        'フォーム上のコントロール許可を再設定
        intReturn = MIntCordinateFormState()
        '接続解除を通知
        'MSubSendEventInfo(PSTrDivision, "IRIS", "DISCONNECT")
        'MSubSendEventInfo(PSTrDivision, "IRIS", "CordinateFormState", "")

        Return intReturn

    End Function

    ''' <summary>
    ''' スキーマ変更
    ''' </summary>
    Private Sub cmbSchemaListIRIS_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbSchemaList_IRIS.SelectedIndexChanged

        Dim intReturn As Integer

        PSTrTargetSchema = CType(sender, System.Windows.Forms.ComboBox).SelectedItem.ToString

        intReturn = MIntGetSchemaTableIRIS(PSTrTargetSchema)

        If intReturn <> csINTFunction_Ok Then
            'MSubSendMessege("スキーマ:" & PSTrTargetSchema & " のテーブルの取得に失敗しました。", csINTFunction_Error)
        End If

        'フォーム上のコントロール許可を再設定
        intReturn = MIntCordinateFormState()
        'MSubSendEventInfo(PSTrDivision, "", "CordinateFormState", "")

    End Sub

    ''' <summary>
    ''' スキーマコンボボックスを設定
    ''' </summary>
    Private Function MIntSetSchemaBoxIRIS(ByVal pmvstrSectionName As String) As Integer

        Dim frmconnectselect As New frmSelectConnection

        Dim IntReturn As Integer = 0

        Dim lstschema As New List(Of String)
        lstschema.Clear()

        Try
            PCLlIris.MIntGetSchema(lstschema)
            'スキーマコンボボックスをクリア
            cmbSchemaList_IRIS.Items.Clear()


            'スキーマコンボボックスを再設定
            For Each strSchema As String In lstschema
                cmbSchemaList_IRIS.Items.Add(strSchema)
            Next

            '最初に登録されているものを表示
            'cmbSchemaList_IRIS.SelectedIndex = 0

        Catch ex As Exception

            'Call MSubSendMessege("スキーマ情報取得失敗", csINTFunction_Error)

            Return csINTFunction_Error

        End Try

        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' スキーマ選択
    ''' </summary>
    Private Sub cmbSchemaListIRIS_TextUpdate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbSchemaList_IRIS.TextUpdate

        Dim intReturn As Integer

        PSTrTargetSchema = CType(sender, System.Windows.Forms.ComboBox).Text

        intReturn = MIntGetSchemaTableIRIS(PSTrTargetSchema)

        If intReturn <> csINTFunction_Ok Then
            'MSubSendMessege("スキーマ:" & PSTrTargetSchema & " のテーブルの取得に失敗しました。", csINTFunction_Error)
        End If

        'フォーム上のコントロール許可を再設定
        intReturn = MIntCordinateFormState()
        'MSubSendEventInfo(PSTrDivision, "", "CordinateFormState", "")

    End Sub

    ''' <summary>
    ''' IRISテーブル一覧の取得
    ''' </summary>
    Private Function MIntGetSchemaTableIRIS(Optional ByVal pmvstrSchema As String = "") As Integer

        Dim IntReturn As Integer = 0

        Dim lstTables As New List(Of String)
        Dim strTableName As String

        Try

            'スキーマテーブルの取得
            PCLlIris.MIntGetSchemaTable(lstTables, pmvstrSchema)

            '### コンボボックスに反映する
            cmbTableList_IRIS.Items.Clear()

            '##S TRMC-9999-999 ctc畔柳（Man・Go!対応）
            'スキーマ内全テーブル比較対応
            cmbTableList_IRIS.Items.Add("*")
            '##E TRMC-9999-999

            For Each strTableName In lstTables

                'テーブル名にはスキーマ名が入っている場合除外して登録する
                If strTableName.IndexOf(".") >= 0 Then
                    strTableName = strTableName.Split("."c)(1)
                End If

                'コンボボックスに追加
                cmbTableList_IRIS.Items.Add(strTableName)

            Next

            'デフォルトインデックスを選択
            If cmbTableList_IRIS.Items.Count > 0 Then
                cmbTableList_IRIS.SelectedIndex = 0
            End If

        Catch ex As Exception

            Return csINTFunction_Error

        End Try

        Return csINTFunction_Ok

    End Function

    ''' <summary>
    ''' テーブル変更
    ''' </summary>
    Private Sub cmbTableList_IRIS_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbTableList_IRIS.SelectedIndexChanged

        Dim intReturn As Integer

        PSTrTargetTable = CType(sender, System.Windows.Forms.ComboBox).SelectedItem.ToString

        'フォーム上のコントロール許可を再設定
        intReturn = MIntCordinateFormState()
        'MSubSendEventInfo(PSTrDivision, "", "CordinateFormState", "")

    End Sub

    ''' <summary>
    ''' テーブル選択
    ''' </summary>
    Private Sub cmbTableList_IRIS_TextUpdate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbTableList_IRIS.TextUpdate


        Dim intReturn As Integer

        PSTrTargetTable = CType(sender, System.Windows.Forms.ComboBox).Text

        'フォーム上のコントロール許可を再設定
        intReturn = MIntCordinateFormState()
        'MSubSendEventInfo(PSTrDivision, "", "CordinateFormState", "")

    End Sub

#End Region

End Class