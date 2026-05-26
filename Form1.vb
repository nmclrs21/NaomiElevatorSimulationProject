Public Class frmElevator
    ' Variables for Movement
    Dim targetTop As Integer
    Dim moveSpeed As Integer = 3
    Dim floor1 As Integer
    Dim floor2 As Integer
    Dim floor3 As Integer


    ' Variables for Doors
    Dim doorSpeed As Integer = 5
    Dim doorState As String = "Closed"
    Dim pendingFloor As Integer = 0

    ' Door positions
    Dim originalDoorLeft As Integer
    Dim doorGap As Integer = 60

    Private Sub frmElevator_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalDoorLeft = pnlLeftDoor.Left
        ' FLOOR AUTO SETUP
        floor1 = pnlShaft.Height - pnlCabin.Height
        floor2 = (pnlShaft.Height - pnlCabin.Height) \ 2
        floor3 = 30

    End Sub

    ' --- BUTTONS ---

    Private Sub btnFloor1_Click(sender As Object, e As EventArgs) Handles btnFloor1.Click
        Call MoveToFloor(1, floor1)
    End Sub

    Private Sub btnFloor2_Click(sender As Object, e As EventArgs) Handles btnFloor2.Click
        Call MoveToFloor(2, floor2)
    End Sub

    Private Sub btnFloor3_Click(sender As Object, e As EventArgs) Handles btnFloor3.Click
        Call MoveToFloor(3, floor3)
    End Sub

    Private Sub MoveToFloor(floorNum As Integer, topPos As Integer)
        lblFloor.Text = "Going to Floor " & floorNum
        targetTop = topPos

        If doorState <> "Closed" Then
            pendingFloor = floorNum
            doorState = "Closing"
            tmrDoor.Start()
        Else
            pendingFloor = 0
            tmrMove.Start()
        End If
    End Sub

    ' --- MOVEMENT TIMER ---

    Private Sub tmrMove_Tick(sender As Object, e As EventArgs) Handles tmrMove.Tick
        If Math.Abs(pnlCabin.Top - targetTop) <= moveSpeed Then
            pnlCabin.Top = targetTop
            tmrMove.Stop()
            lblFloor.Text = "Arrived"
            doorState = "Opening"
            tmrDoor.Start()
        ElseIf pnlCabin.Top > targetTop Then
            pnlCabin.Top -= moveSpeed
        Else
            pnlCabin.Top += moveSpeed
        End If
    End Sub

    ' --- DOOR TIMER ---

    Private Sub tmrDoor_Tick(sender As Object, e As EventArgs) Handles tmrDoor.Tick

        If doorState = "Opening" Then
            If pnlLeftDoor.Left > originalDoorLeft - doorGap Then
                pnlLeftDoor.Left -= doorSpeed
                pnlRightDoor.Left += doorSpeed
            Else
                tmrDoor.Stop()
                doorState = "Open"
            End If

        ElseIf doorState = "Closing" Then
            If pnlLeftDoor.Left < originalDoorLeft Then
                pnlLeftDoor.Left += doorSpeed
                pnlRightDoor.Left -= doorSpeed
            Else
                tmrDoor.Stop()
                doorState = "Closed"

                If pendingFloor > 0 Then
                    If pendingFloor = 1 Then targetTop = 280
                    If pendingFloor = 2 Then targetTop = 180
                    If pendingFloor = 3 Then targetTop = 30
                    pendingFloor = 0
                    tmrMove.Start()
                End If
            End If
        End If
    End Sub

End Class