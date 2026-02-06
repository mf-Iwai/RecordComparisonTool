
Imports Microsoft.VisualBasic
Imports System.Xml.Linq

Public Class frmSelectConnection

    'コンフィグファイル
    Private CLlConfig As New List(Of classlConfig)

    '接続文字列
    Property PSTrConnectString As String


    Private BlnCancelFlg As Boolean

    Private StrConfigPath As String = ""

    Public Function MIntOpen(ByRef pmrstrConnectstring As String, ByVal pmvstrConfigPath As String) As Integer

        'コンフィグオープン
        Dim strConfigPath As String

        'コンフィグ内容
        Dim xmlDoc As XDocument

        'キャンセルフラグ（接続可否）
        BlnCancelFlg = True

        'このアプリケーション(.exe)のある階層でConfigファイルを探す
        strConfigPath = My.Application.Info.DirectoryPath & "\" & My.Settings.ConfigFileName

        If IO.File.Exists(strConfigPath) = False Then
            'intReturn = CLlSettingMDB.MINtConnect(strSettingPath, "")

            'If intReturn <> csINTFunction_Ok Then
            '    Call MessageBox.Show("Settingマスタのアクセスに失敗しました。" & Environment.NewLine & strSettingPath, "エラー", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error)
            'End If
        End If


        'コンフィグファイル読み込み
        xmlDoc = XDocument.Load(strConfigPath)

        Dim xmlElements = xmlDoc...<Connection>

        For Each xmlElement In xmlElements
            Dim clsConfig As New classlConfig With {
                .Name = xmlElement.@name,
                .Server = xmlElement.<Server>.Value,
                .Port = Integer.Parse(xmlElement.<Port>.Value),
                .IRISNamespace = xmlElement.<Namespace>.Value,
                .UserId = xmlElement.<UserId>.Value,
                .Password = xmlElement.<Password>.Value
            }

            CLlConfig.Add(clsConfig)
        Next

        'リスト表示
        cmbRegisterName.Items.Clear()

        For Each clsConnection In CLlConfig
            If clsConnection.Name <> "" Then
                cmbRegisterName.Items.Add(clsConnection.Name.ToString())
            End If
        Next

        'デフォルト表示
        cmbRegisterName.SelectedIndex = 0

        '画面表示
        Me.ShowDialog()

        If BlnCancelFlg = True Then
            Return csINTFunction_Cancel
        Else
            '接続文字列を返す
            pmrstrConnectstring = PSTrConnectString
            Return csINTFunction_Ok
        End If


    End Function


    '接続ボタン_クリック
    Private Sub cmdConnectCache_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdConnectCache.Click

        Dim strConnectString As String = ""

        Try

            strConnectString = strConnectString & "Server =" & txtCacheServer.Text & ";"
            strConnectString = strConnectString & "Port =" & txtCachePort.Text & ";"
            strConnectString = strConnectString & "Namespace =" & txtCacheNameSpace.Text & ";"
            strConnectString = strConnectString & "Password =" & txtCachePassWord.Text & ";"
            strConnectString = strConnectString & "USER ID =" & txtCacheUser.Text & ";"

            strConnectString = strConnectString & "Pooling = false"

            PSTrConnectString = "[" & cmbRegisterName.SelectedItem.ToString & "]" & strConnectString

        Catch ex As Exception
            'IntReturn = MintSendToMessageBord("Ens接続失敗")
            'IntReturn = MintDisConnectFromCache()
        End Try

        BlnCancelFlg = False
        Me.Close()

    End Sub


    'キャンセルボタン_クリック
    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
        BlnCancelFlg = True
        Me.Close()
    End Sub

    'コンボボックス_変更
    Private Sub cmbRegisterName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbRegisterName.SelectedIndexChanged

        For Each clsConnection In CLlConfig
            If cmbRegisterName.SelectedItem = clsConnection.Name Then
                txtCacheServer.Text = clsConnection.Server
                txtCachePort.Text = clsConnection.Port
                txtCacheNameSpace.Text = clsConnection.IRISNamespace
                txtCacheUser.Text = clsConnection.UserId
                txtCachePassWord.Text = clsConnection.Password
            End If
        Next

    End Sub


End Class