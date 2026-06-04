Public Class Form1

    ' ===== ENUMERATIONS =====
    Private Enum ElevatorDirection
        Idle
        MovingUp
        MovingDown
    End Enum

    Private Enum DoorState
        Closed
        Opening
        Open
        Closing
    End Enum

    ' ===== STATE VARIABLES =====
    Private currentFloor As Integer = 1
    Private direction As ElevatorDirection = ElevatorDirection.Idle
    Private currentDoorState As DoorState = DoorState.Closed
    Private requestQueue As New List(Of Integer)

    ' ===== UI CONTROL REFERENCES =====
    Private pnlBuilding As Panel
    Private pnlShaft As Panel
    Private pnlCarLeft As Panel
    Private pnlCarRight As Panel
    Private pnlCarInterior As Panel
    Private pnlControlPanel As Panel
    Private pnlDoors As Panel
    Private lblFloorDisplay As Panel
    Private lblDirection As Panel
    Private lblDoorStatus As Label
    Private lblStatus As ToolStripStatusLabel
    Private pnlQueueDisplay As Panel
    Private lblQueueText As Label
    Private floorPanels(4) As Panel
    Private callUpBtns(4) As Button
    Private callDownBtns(4) As Button
    Private upIndicators(4) As Label
    Private downIndicators(4) As Label
    Private floorBtns(4) As Button
    Private floorBadges(4) As Label

    ' ===== LAYOUT CONSTANTS =====
    Private Const FLOOR_HEIGHT As Integer = 155
    Private Const CAR_WIDTH As Integer = 112
    Private Const CAR_HEIGHT As Integer = 122
    Private Const DOOR_HEIGHT As Integer = 110
    Private Const MOVE_SPEED As Integer = 5
    Private Const SHAFT_WIDTH As Integer = 130

    ' ===== COLORS =====
    Private ReadOnly CLR_BG As Color = Color.FromArgb(22, 22, 32)
    Private ReadOnly CLR_PANEL As Color = Color.FromArgb(35, 35, 50)
    Private ReadOnly CLR_FLOOR As Color = Color.FromArgb(40, 40, 56)
    Private ReadOnly CLR_FLOOR_ALT As Color = Color.FromArgb(36, 36, 52)
    Private ReadOnly CLR_SHAFT As Color = Color.FromArgb(22, 22, 34)
    Private ReadOnly CLR_CAR As Color = Color.FromArgb(50, 175, 150)
    Private ReadOnly CLR_CAR_DARK As Color = Color.FromArgb(38, 140, 120)
    Private ReadOnly CLR_INTERIOR As Color = Color.FromArgb(75, 75, 95)
    Private ReadOnly CLR_ACCENT As Color = Color.FromArgb(0, 200, 170)
    Private ReadOnly CLR_ACCENT_DIM As Color = Color.FromArgb(0, 140, 120)
    Private ReadOnly CLR_BTN As Color = Color.FromArgb(48, 48, 66)
    Private ReadOnly CLR_BTN_LIT As Color = Color.FromArgb(0, 180, 150)
    Private ReadOnly CLR_BTN_HOVER As Color = Color.FromArgb(60, 60, 80)
    Private ReadOnly CLR_UP As Color = Color.FromArgb(46, 204, 113)
    Private ReadOnly CLR_DOWN As Color = Color.FromArgb(231, 76, 60)
    Private ReadOnly CLR_INACTIVE As Color = Color.FromArgb(55, 55, 72)
    Private ReadOnly CLR_TEXT As Color = Color.FromArgb(240, 240, 250)
    Private ReadOnly CLR_DIM As Color = Color.FromArgb(110, 110, 135)
    Private ReadOnly CLR_BORDER As Color = Color.FromArgb(55, 55, 75)
    Private ReadOnly CLR_SHADOW As Color = Color.FromArgb(12, 12, 20)
    Private ReadOnly CLR_WINDOW As Color = Color.FromArgb(50, 65, 85)
    Private ReadOnly CLR_WINDOW_LIT As Color = Color.FromArgb(70, 100, 130)
    Private ReadOnly CLR_RAIL As Color = Color.FromArgb(35, 35, 48)

    ' ========================================
    '  ROUNDED PANEL CLASS
    ' ========================================
    Private Class RoundedPanel
        Inherits Panel

        Private _radius As Integer = 10
        Private _borderColor As Color = Color.Empty

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property CornerRadius As Integer
            Get
                Return _radius
            End Get
            Set(value As Integer)
                _radius = value
                Invalidate()
            End Set
        End Property

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property BorderColor As Color
            Get
                Return _borderColor
            End Get
            Set(value As Color)
                _borderColor = value
                Invalidate()
            End Set
        End Property

        Public Sub New()
        End Sub

        Protected Overrides Sub OnPaintBackground(pevent As PaintEventArgs)
            Dim g = pevent.Graphics
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Dim r = Me.ClientRectangle
            If r.Width <= 0 OrElse r.Height <= 0 Then
                MyBase.OnPaintBackground(pevent)
                Return
            End If
            Using path = GetRoundedRect(r, _radius)
                Using brush As New SolidBrush(BackColor)
                    g.FillPath(brush, path)
                End Using
                If _borderColor <> Color.Empty Then
                    Using pen As New Pen(_borderColor, 1.5F)
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using
        End Sub

        Private Function GetRoundedRect(rect As Rectangle, r As Integer) As Drawing2D.GraphicsPath
            Dim path As New Drawing2D.GraphicsPath()
            Dim d As Integer = r * 2
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class

    ' ========================================
    '  FORM LOAD - Build entire UI
    ' ========================================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = CLR_BG
        Me.Font = New Font("Segoe UI", 9)

        BuildStatusBar()
        BuildBuildingPanel()
        BuildControlPanel()
        BuildShaftAndDoors()
        BuildFloorElements()
        PositionCarAtFloor(1)

        UpdateFloorDisplay()
        UpdateDirectionDisplay()
        UpdateDoorDisplay()
        UpdateQueueDisplay()
        SetStatus("Idle - Ready")
    End Sub

    ' ----- Form Background Gradient -----
    Private Sub PaintFormBackground(sender As Object, e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        Using brush As New Drawing2D.LinearGradientBrush(
            Me.ClientRectangle,
            Color.FromArgb(18, 18, 28),
            Color.FromArgb(28, 28, 42),
            Drawing2D.LinearGradientMode.Vertical)
            g.FillRectangle(brush, Me.ClientRectangle)
        End Using
    End Sub

    ' ----- Status Bar -----
    Private Sub BuildStatusBar()
        Dim strip As New StatusStrip()
        strip.BackColor = Color.FromArgb(16, 16, 24)
        strip.SizingGrip = False
        strip.Dock = DockStyle.Bottom
        strip.Padding = New Padding(8, 2, 8, 2)
        lblStatus = New ToolStripStatusLabel("Idle")
        lblStatus.ForeColor = CLR_TEXT
        lblStatus.Spring = True
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        lblStatus.Font = New Font("Segoe UI", 9.5F)
        strip.Items.Add(lblStatus)
        Me.Controls.Add(strip)
    End Sub

    ' ----- Building Visualization Panel -----
    Private Sub BuildBuildingPanel()
        pnlBuilding = New Panel()
        pnlBuilding.Location = New Point(10, 10)
        pnlBuilding.Size = New Size(620, 645)
        pnlBuilding.BackColor = CLR_PANEL
        pnlBuilding.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(pnlBuilding)
    End Sub

    ' ----- Building Facade Paint (windows on sides) -----
    Private Sub PaintBuildingFacade(sender As Object, e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        Dim shaftX As Integer = (620 - SHAFT_WIDTH) \ 2

        For floor As Integer = 1 To 4
            Dim floorTop As Integer = (4 - floor) * FLOOR_HEIGHT

            ' Floor divider line
            If floor < 4 Then
                Using pen As New Pen(Color.FromArgb(40, 55, 55, 72), 1.0F)
                    g.DrawLine(pen, 5, floorTop + FLOOR_HEIGHT, 615, floorTop + FLOOR_HEIGHT)
                End Using
            End If

            ' Windows on LEFT side of shaft
            For w As Integer = 0 To 2
                Dim wx As Integer = 95 + w * 45
                Dim wy As Integer = floorTop + 35
                If wx + 30 < shaftX - 70 Then
                    Dim lit As Boolean = ((floor + w) Mod 3 = 0)
                    Using brush As New SolidBrush(If(lit, CLR_WINDOW_LIT, CLR_WINDOW))
                        g.FillRectangle(brush, wx, wy, 28, 38)
                    End Using
                    Using pen As New Pen(Color.FromArgb(55, 75, 95), 1.0F)
                        g.DrawRectangle(pen, wx, wy, 28, 38)
                        g.DrawLine(pen, wx + 14, wy, wx + 14, wy + 38)
                        g.DrawLine(pen, wx, wy + 19, wx + 28, wy + 19)
                    End Using
                End If
            Next

            ' Windows on RIGHT side of shaft
            Dim rightStart As Integer = shaftX + SHAFT_WIDTH + 55
            For w As Integer = 0 To 2
                Dim wx As Integer = rightStart + w * 45
                Dim wy As Integer = floorTop + 35
                If wx + 30 < 610 Then
                    Dim lit As Boolean = ((floor + w + 1) Mod 3 = 0)
                    Using brush As New SolidBrush(If(lit, CLR_WINDOW_LIT, CLR_WINDOW))
                        g.FillRectangle(brush, wx, wy, 28, 38)
                    End Using
                    Using pen As New Pen(Color.FromArgb(55, 75, 95), 1.0F)
                        g.DrawRectangle(pen, wx, wy, 28, 38)
                        g.DrawLine(pen, wx + 14, wy, wx + 14, wy + 38)
                        g.DrawLine(pen, wx, wy + 19, wx + 28, wy + 19)
                    End Using
                End If
            Next
        Next

        ' Building title at top
        Using fnt As New Font("Segoe UI", 8, FontStyle.Bold)
            Using brush As New SolidBrush(Color.FromArgb(50, 100, 100, 120))
                g.DrawString("ELEVATOR SIMULATION", fnt, brush, 220, 5)
            End Using
        End Using
    End Sub

    ' ----- Control Panel (right side) -----
    Private Sub BuildControlPanel()
        pnlControlPanel = New Panel()
        pnlControlPanel.Location = New Point(645, 10)
        pnlControlPanel.Size = New Size(340, 645)
        pnlControlPanel.BackColor = CLR_PANEL
        pnlControlPanel.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(pnlControlPanel)

        Dim y As Integer = 18

        ' Header with accent color
        Dim pnlHeader As New Panel()
        pnlHeader.Location = New Point(1, 1)
        pnlHeader.Size = New Size(338, 52)
        pnlHeader.BackColor = Color.FromArgb(0, 85, 72)
        Dim lblTitle As New Label()
        lblTitle.Text = ChrW(&H25A0) & "  ELEVATOR CONTROLS"
        lblTitle.ForeColor = Color.White
        lblTitle.Font = New Font("Segoe UI", 15, FontStyle.Bold)
        lblTitle.Dock = DockStyle.Fill
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        lblTitle.Padding = New Padding(18, 0, 0, 0)
        pnlHeader.Controls.Add(lblTitle)
        pnlControlPanel.Controls.Add(pnlHeader)
        y += 62

        ' Current Floor Display
        Dim lblFloorHdr As New Label()
        lblFloorHdr.Text = "CURRENT FLOOR"
        lblFloorHdr.ForeColor = CLR_DIM
        lblFloorHdr.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblFloorHdr.Location = New Point(20, y)
        lblFloorHdr.AutoSize = True
        pnlControlPanel.Controls.Add(lblFloorHdr)
        y += 22

        lblFloorDisplay = New Panel()
        lblFloorDisplay.Location = New Point(20, y)
        lblFloorDisplay.Size = New Size(300, 80)
        lblFloorDisplay.BackColor = Color.FromArgb(28, 28, 42)
        lblFloorDisplay.BorderStyle = BorderStyle.FixedSingle
        Dim lblFloorNum As New Label()
        lblFloorNum.Text = "1"
        lblFloorNum.ForeColor = CLR_ACCENT
        lblFloorNum.Font = New Font("Segoe UI", 44, FontStyle.Bold)
        lblFloorNum.Dock = DockStyle.Fill
        lblFloorNum.TextAlign = ContentAlignment.MiddleCenter
        lblFloorDisplay.Controls.Add(lblFloorNum)
        pnlControlPanel.Controls.Add(lblFloorDisplay)
        ' Store reference to the inner label for updates
        lblFloorDisplay.Tag = lblFloorNum
        y += 90

        ' Direction
        Dim lblDirHdr As New Label()
        lblDirHdr.Text = "DIRECTION"
        lblDirHdr.ForeColor = CLR_DIM
        lblDirHdr.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblDirHdr.Location = New Point(20, y)
        lblDirHdr.AutoSize = True
        pnlControlPanel.Controls.Add(lblDirHdr)
        y += 22

        lblDirection = New Panel()
        lblDirection.Location = New Point(20, y)
        lblDirection.Size = New Size(300, 45)
        lblDirection.BackColor = Color.FromArgb(28, 28, 42)
        lblDirection.BorderStyle = BorderStyle.FixedSingle
        Dim lblDirText As New Label()
        lblDirText.Text = ChrW(&H2014)
        lblDirText.ForeColor = CLR_INACTIVE
        lblDirText.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        lblDirText.Dock = DockStyle.Fill
        lblDirText.TextAlign = ContentAlignment.MiddleCenter
        lblDirection.Controls.Add(lblDirText)
        pnlControlPanel.Controls.Add(lblDirection)
        lblDirection.Tag = lblDirText
        y += 55

        ' Separator
        pnlControlPanel.Controls.Add(MakeSeparator(20, y, 300))
        y += 12

        ' Floor Buttons
        Dim lblBtnHdr As New Label()
        lblBtnHdr.Text = "SELECT FLOOR"
        lblBtnHdr.ForeColor = CLR_DIM
        lblBtnHdr.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblBtnHdr.Location = New Point(20, y)
        lblBtnHdr.AutoSize = True
        pnlControlPanel.Controls.Add(lblBtnHdr)
        y += 24

        For i As Integer = 1 To 4
            Dim floor As Integer = i
            Dim col As Integer = (i - 1) Mod 2
            Dim row As Integer = (i - 1) \ 2
            Dim bx As Integer = 20 + col * 155
            Dim by As Integer = y + row * 55
            Dim btn As New Button()
            btn.Text = "Floor " & floor
            btn.Size = New Size(145, 48)
            btn.Location = New Point(bx, by)
            btn.Font = New Font("Segoe UI", 12, FontStyle.Bold)
            StyleButton(btn, CLR_BTN)
            AddHandler btn.Click, Sub(s2 As Object, e2 As EventArgs)
                                      HandleFloorButton(floor)
                                  End Sub
            pnlControlPanel.Controls.Add(btn)
            floorBtns(i) = btn
        Next
        y += 118

        ' Separator
        pnlControlPanel.Controls.Add(MakeSeparator(20, y, 300))
        y += 12

        ' Door Buttons
        Dim lblDoorHdr As New Label()
        lblDoorHdr.Text = "DOOR CONTROLS"
        lblDoorHdr.ForeColor = CLR_DIM
        lblDoorHdr.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblDoorHdr.Location = New Point(20, y)
        lblDoorHdr.AutoSize = True
        pnlControlPanel.Controls.Add(lblDoorHdr)
        y += 24

        Dim btnOpen As New Button()
        btnOpen.Text = ChrW(&H25C0) & "  OPEN"
        btnOpen.Size = New Size(145, 48)
        btnOpen.Location = New Point(20, y)
        btnOpen.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        StyleButton(btnOpen, Color.FromArgb(25, 90, 75))
        AddHandler btnOpen.Click, Sub(s2 As Object, e2 As EventArgs) btnOpenDoor_Click()
        pnlControlPanel.Controls.Add(btnOpen)

        Dim btnClose As New Button()
        btnClose.Text = "CLOSE  " & ChrW(&H25B6)
        btnClose.Size = New Size(145, 48)
        btnClose.Location = New Point(175, y)
        btnClose.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        StyleButton(btnClose, Color.FromArgb(110, 40, 35))
        AddHandler btnClose.Click, Sub(s2 As Object, e2 As EventArgs) btnCloseDoor_Click()
        pnlControlPanel.Controls.Add(btnClose)
        y += 56

        ' Door Status
        lblDoorStatus = New Label()
        lblDoorStatus.Text = "Doors: Closed"
        lblDoorStatus.ForeColor = CLR_DIM
        lblDoorStatus.Font = New Font("Segoe UI", 10)
        lblDoorStatus.Location = New Point(20, y)
        lblDoorStatus.AutoSize = True
        pnlControlPanel.Controls.Add(lblDoorStatus)
        y += 28

        ' Separator
        pnlControlPanel.Controls.Add(MakeSeparator(20, y, 300))
        y += 12

        ' Request Queue Display
        Dim lblQueueHdr As New Label()
        lblQueueHdr.Text = "PENDING REQUESTS"
        lblQueueHdr.ForeColor = CLR_DIM
        lblQueueHdr.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblQueueHdr.Location = New Point(20, y)
        lblQueueHdr.AutoSize = True
        pnlControlPanel.Controls.Add(lblQueueHdr)
        y += 22

        pnlQueueDisplay = New Panel()
        pnlQueueDisplay.Location = New Point(20, y)
        pnlQueueDisplay.Size = New Size(300, 35)
        pnlQueueDisplay.BackColor = Color.FromArgb(28, 28, 42)
        pnlQueueDisplay.BorderStyle = BorderStyle.FixedSingle
        lblQueueText = New Label()
        lblQueueText.Text = "None"
        lblQueueText.ForeColor = CLR_DIM
        lblQueueText.Font = New Font("Segoe UI", 10)
        lblQueueText.Dock = DockStyle.Fill
        lblQueueText.TextAlign = ContentAlignment.MiddleCenter
        pnlQueueDisplay.Controls.Add(lblQueueText)
        pnlControlPanel.Controls.Add(pnlQueueDisplay)
        y += 45

        ' Reset Button
        Dim btnReset As New Button()
        btnReset.Text = ChrW(&H21BB) & "  RESET SIMULATION"
        btnReset.Size = New Size(300, 38)
        btnReset.Location = New Point(20, y)
        btnReset.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        StyleButton(btnReset, Color.FromArgb(70, 40, 42))
        AddHandler btnReset.Click, Sub(s2 As Object, e2 As EventArgs) ResetSimulation()
        pnlControlPanel.Controls.Add(btnReset)
    End Sub

    ' ----- Control Panel Background Paint -----
    Private Sub PaintControlPanelBg(sender As Object, e As PaintEventArgs)
        ' Subtle inner glow at top
        Dim g = e.Graphics
        Using brush As New Drawing2D.LinearGradientBrush(
            New Rectangle(0, 52, 340, 30),
            Color.FromArgb(20, 0, 100, 85),
            Color.Transparent,
            Drawing2D.LinearGradientMode.Vertical)
            g.FillRectangle(brush, New Rectangle(0, 52, 340, 30))
        End Using
    End Sub

    ' ----- Shaft, Car, and Doors -----
    Private Sub BuildShaftAndDoors()
        Dim shaftX As Integer = (620 - SHAFT_WIDTH) \ 2
        pnlShaft = New Panel()
        pnlShaft.Location = New Point(shaftX, 0)
        pnlShaft.Size = New Size(SHAFT_WIDTH, FLOOR_HEIGHT * 4)
        pnlShaft.BackColor = CLR_SHAFT
        pnlBuilding.Controls.Add(pnlShaft)

        pnlDoors = New Panel()
        pnlDoors.Size = New Size(CAR_WIDTH, CAR_HEIGHT)
        pnlDoors.BackColor = Color.Transparent
        pnlShaft.Controls.Add(pnlDoors)

        ' Car interior (visible when doors open)
        pnlCarInterior = New Panel()
        pnlCarInterior.Size = New Size(CAR_WIDTH - 10, DOOR_HEIGHT - 8)
        pnlCarInterior.Location = New Point(5, (CAR_HEIGHT - DOOR_HEIGHT) \ 2 + 4)
        pnlCarInterior.BackColor = CLR_INTERIOR
        pnlDoors.Controls.Add(pnlCarInterior)

        Dim halfW As Integer = CAR_WIDTH \ 2
        pnlCarLeft = New Panel()
        pnlCarLeft.Size = New Size(halfW, DOOR_HEIGHT)
        pnlCarLeft.Location = New Point(0, (CAR_HEIGHT - DOOR_HEIGHT) \ 2)
        pnlCarLeft.BackColor = CLR_CAR
        pnlDoors.Controls.Add(pnlCarLeft)

        pnlCarRight = New Panel()
        pnlCarRight.Size = New Size(halfW, DOOR_HEIGHT)
        pnlCarRight.Location = New Point(halfW, (CAR_HEIGHT - DOOR_HEIGHT) \ 2)
        pnlCarRight.BackColor = CLR_CAR
        pnlDoors.Controls.Add(pnlCarRight)
    End Sub

    ' ----- Shaft Paint (rails + floor markers) -----
    Private Sub PaintShaftDetails(sender As Object, e As PaintEventArgs)
        Dim g = e.Graphics
        Dim sw As Integer = SHAFT_WIDTH

        ' Rail lines
        Using railPen As New Pen(CLR_RAIL, 2)
            g.DrawLine(railPen, 8, 0, 8, FLOOR_HEIGHT * 4)
            g.DrawLine(railPen, sw - 8, 0, sw - 8, FLOOR_HEIGHT * 4)
        End Using

        ' Floor markers (dashed lines at each floor level)
        For floor As Integer = 1 To 4
            Dim floorTop As Integer = (4 - floor) * FLOOR_HEIGHT
            Dim centerY As Integer = floorTop + FLOOR_HEIGHT \ 2

            Using pen As New Pen(Color.FromArgb(30, 100, 100, 120), 1)
                pen.DashStyle = Drawing2D.DashStyle.Dot
                g.DrawLine(pen, 2, floorTop, sw - 2, floorTop)
            End Using
        Next
    End Sub

    ' ----- Door Panel Paint (metallic look) -----
    Private Sub PaintDoorPanel(sender As Object, e As PaintEventArgs)
        Dim pnl = CType(sender, Panel)
        Dim rect = pnl.ClientRectangle
        If rect.Width <= 0 OrElse rect.Height <= 0 Then Return
        Dim g = e.Graphics

        ' Metallic gradient
        Using brush As New Drawing2D.LinearGradientBrush(
            rect, CLR_CAR, CLR_CAR_DARK, Drawing2D.LinearGradientMode.Horizontal)
            g.FillRectangle(brush, rect)
        End Using

        ' Center line groove
        Dim midX As Integer = If(pnl Is pnlCarLeft, rect.Right - 2, 2)
        Using pen As New Pen(Color.FromArgb(60, 0, 0, 0), 2)
            g.DrawLine(pen, midX, 5, midX, rect.Height - 5)
        End Using

        ' Top/bottom edge highlights
        Using penTop As New Pen(Color.FromArgb(30, 255, 255, 255), 1)
            g.DrawLine(penTop, 2, 1, rect.Width - 2, 1)
        End Using
        Using penBot As New Pen(Color.FromArgb(40, 0, 0, 0), 1)
            g.DrawLine(penBot, 2, rect.Height - 1, rect.Width - 2, rect.Height - 1)
        End Using
    End Sub

    ' ----- Floor Panels, Call Buttons, Indicators -----
    Private Sub BuildFloorElements()
        Dim shaftX As Integer = pnlShaft.Left
        Dim shaftW As Integer = pnlShaft.Width

        For floor As Integer = 1 To 4
            Dim floorTop As Integer = (4 - floor) * FLOOR_HEIGHT

            ' Floor background panel
            Dim fp As New Panel()
            fp.Location = New Point(0, floorTop)
            fp.Size = New Size(620, FLOOR_HEIGHT)
            fp.BackColor = If(floor Mod 2 = 0, CLR_FLOOR, CLR_FLOOR_ALT)
            fp.BorderStyle = BorderStyle.None
            pnlBuilding.Controls.Add(fp)
            floorPanels(floor) = fp

            ' Floor badge (simple label)
            Dim badge As New Label()
            badge.Text = "F" & floor
            badge.Size = New Size(52, 52)
            badge.Location = New Point(15, 50)
            badge.BackColor = If(floor = 1, CLR_ACCENT, Color.FromArgb(45, 45, 62))
            badge.ForeColor = Color.White
            badge.Font = New Font("Segoe UI", 18, FontStyle.Bold)
            badge.TextAlign = ContentAlignment.MiddleCenter
            badge.BorderStyle = BorderStyle.FixedSingle
            fp.Controls.Add(badge)
            floorBadges(floor) = badge

            ' Floor sub-label
            Dim fsub As New Label()
            fsub.Text = If(floor = 1, "Ground Floor", "Level " & floor)
            fsub.Font = New Font("Segoe UI", 9)
            fsub.ForeColor = CLR_DIM
            fsub.Location = New Point(75, 68)
            fsub.AutoSize = True
            fp.Controls.Add(fsub)

            ' Call Up Button (floors 1-3)
            If floor < 4 Then
                Dim upBtn As New Button()
                upBtn.Text = ChrW(&H25B2)
                upBtn.Size = New Size(38, 36)
                upBtn.Location = New Point(shaftX - 58, 42)
                upBtn.Font = New Font("Segoe UI", 12)
                StyleButton(upBtn, CLR_BTN)
                Dim upFloor As Integer = floor
                AddHandler upBtn.Click, Sub(s2 As Object, e2 As EventArgs)
                                            HandleCallButton(upFloor, True)
                                        End Sub
                fp.Controls.Add(upBtn)
                callUpBtns(floor) = upBtn
            End If

            ' Call Down Button (floors 2-4)
            If floor > 1 Then
                Dim dnBtn As New Button()
                dnBtn.Text = ChrW(&H25BC)
                dnBtn.Size = New Size(38, 36)
                dnBtn.Location = New Point(shaftX - 58, 85)
                dnBtn.Font = New Font("Segoe UI", 12)
                StyleButton(dnBtn, CLR_BTN)
                Dim dnFloor As Integer = floor
                AddHandler dnBtn.Click, Sub(s2 As Object, e2 As EventArgs)
                                            HandleCallButton(dnFloor, False)
                                        End Sub
                fp.Controls.Add(dnBtn)
                callDownBtns(floor) = dnBtn
            End If

            ' Up indicator (right of shaft) - glowing circle
            If floor < 4 Then
                Dim upInd As New Label()
                upInd.Text = ChrW(&H25B2)
                upInd.Font = New Font("Segoe UI", 14)
                upInd.ForeColor = CLR_INACTIVE
                upInd.Location = New Point(shaftX + shaftW + 15, 48)
                upInd.AutoSize = True
                fp.Controls.Add(upInd)
                upIndicators(floor) = upInd
            End If

            ' Down indicator (right of shaft)
            If floor > 1 Then
                Dim dnInd As New Label()
                dnInd.Text = ChrW(&H25BC)
                dnInd.Font = New Font("Segoe UI", 14)
                dnInd.ForeColor = CLR_INACTIVE
                dnInd.Location = New Point(shaftX + shaftW + 15, 82)
                dnInd.AutoSize = True
                fp.Controls.Add(dnInd)
                downIndicators(floor) = dnInd
            End If

            pnlShaft.BringToFront()
        Next
    End Sub

    ' ========================================
    '  EVENT HANDLERS
    ' ========================================

    Private Sub HandleCallButton(floor As Integer, goingUp As Boolean)
        If Not requestQueue.Contains(floor) Then
            requestQueue.Add(floor)
            HighlightCallButton(floor, goingUp)
            SetStatus("Floor " & floor & " called (" & If(goingUp, "Up", "Down") & ")")
            UpdateQueueDisplay()
            ProcessNextRequest()
        End If
    End Sub

    Private Sub HandleFloorButton(floor As Integer)
        If Not requestQueue.Contains(floor) Then
            requestQueue.Add(floor)
            floorBtns(floor).BackColor = CLR_BTN_LIT
            SetStatus("Floor " & floor & " selected")
            UpdateQueueDisplay()
            ProcessNextRequest()
        End If
    End Sub

    Private Sub btnOpenDoor_Click()
        If currentDoorState = DoorState.Closed OrElse currentDoorState = DoorState.Closing Then
            tmrDoor.Stop()
            currentDoorState = DoorState.Opening
            UpdateDoorDisplay()
            tmrDoor.Start()
            SetStatus("Doors opening...")
        End If
    End Sub

    Private Sub btnCloseDoor_Click()
        If currentDoorState = DoorState.Open OrElse currentDoorState = DoorState.Opening Then
            tmrDoor.Stop()
            currentDoorState = DoorState.Closing
            UpdateDoorDisplay()
            tmrDoor.Start()
            SetStatus("Doors closing...")
        End If
    End Sub

    ' ========================================
    '  ELEVATOR LOGIC
    ' ========================================

    Private Sub ProcessNextRequest()
        If direction <> ElevatorDirection.Idle Then Return
        If currentDoorState <> DoorState.Closed AndAlso currentDoorState <> DoorState.Open Then Return
        If requestQueue.Count = 0 Then Return

        If currentDoorState = DoorState.Open AndAlso requestQueue.Contains(currentFloor) Then
            requestQueue.Remove(currentFloor)
            floorBtns(currentFloor).BackColor = CLR_BTN
            UpdateQueueDisplay()
        End If

        If requestQueue.Count = 0 Then Return

        Dim bestFloor As Integer = FindBestNextFloor()
        If bestFloor = currentFloor Then
            If currentDoorState = DoorState.Closed Then
                OpenDoors()
            End If
        Else
            If currentDoorState = DoorState.Open OrElse currentDoorState = DoorState.Opening Then
                tmrDoor.Stop()
                currentDoorState = DoorState.Closing
                UpdateDoorDisplay()
                tmrDoor.Start()
            ElseIf currentDoorState = DoorState.Closed Then
                StartMoving(bestFloor)
            End If
        End If
    End Sub

    Private Function FindBestNextFloor() As Integer
        If requestQueue.Count = 0 Then Return currentFloor
        If direction = ElevatorDirection.MovingUp Then
            Dim above = requestQueue.Where(Function(f) f >= currentFloor).OrderBy(Function(f) f).ToList()
            If above.Count > 0 Then Return above(0)
            Return requestQueue.OrderByDescending(Function(f) f).First()
        ElseIf direction = ElevatorDirection.MovingDown Then
            Dim below = requestQueue.Where(Function(f) f <= currentFloor).OrderByDescending(Function(f) f).ToList()
            If below.Count > 0 Then Return below(0)
            Return requestQueue.OrderBy(Function(f) f).First()
        Else
            Return requestQueue.OrderBy(Function(f) Math.Abs(f - currentFloor)).First()
        End If
    End Function

    Private Sub StartMoving(targetFloor As Integer)
        If targetFloor = currentFloor Then
            OpenDoors()
            Return
        End If

        If targetFloor > currentFloor Then
            direction = ElevatorDirection.MovingUp
        Else
            direction = ElevatorDirection.MovingDown
        End If

        UpdateDirectionDisplay()
        tmrMove.Start()
        SetStatus("Moving to Floor " & targetFloor & "...")
    End Sub

    Private Sub tmrMove_Tick(sender As Object, e As EventArgs) Handles tmrMove.Tick
        Dim targetFloor As Integer = FindBestNextFloor()
        Dim targetY As Integer = GetCarTopForFloor(targetFloor)
        Dim currentY As Integer = pnlDoors.Top

        If Math.Abs(currentY - targetY) <= MOVE_SPEED Then
            pnlDoors.Top = targetY
            tmrMove.Stop()
            ArriveAtFloor(targetFloor)
        Else
            If targetY < currentY Then
                pnlDoors.Top -= MOVE_SPEED
            Else
                pnlDoors.Top += MOVE_SPEED
            End If
        End If
    End Sub

    Private Sub ArriveAtFloor(floor As Integer)
        currentFloor = floor
        direction = ElevatorDirection.Idle
        UpdateFloorDisplay()
        UpdateDirectionDisplay()
        UpdateFloorBadges()
        SetStatus("Arrived at Floor " & floor)

        If floor < 4 AndAlso upIndicators(floor) IsNot Nothing Then
            upIndicators(floor).ForeColor = CLR_UP
        End If
        If floor > 1 AndAlso downIndicators(floor) IsNot Nothing Then
            downIndicators(floor).ForeColor = CLR_DOWN
        End If

        If requestQueue.Contains(floor) Then
            requestQueue.Remove(floor)
            floorBtns(floor).BackColor = CLR_BTN
            UpdateQueueDisplay()
        End If

        OpenDoors()
    End Sub

    ' ========================================
    '  DOOR LOGIC
    ' ========================================

    Private Sub OpenDoors()
        tmrDoor.Stop()
        currentDoorState = DoorState.Opening
        UpdateDoorDisplay()
        tmrDoor.Start()
        SetStatus("Doors opening at Floor " & currentFloor)
    End Sub

    Private Sub tmrDoor_Tick(sender As Object, e As EventArgs) Handles tmrDoor.Tick
        Dim halfW As Integer = CAR_WIDTH \ 2

        If currentDoorState = DoorState.Opening Then
            If pnlCarLeft.Width > 5 Then
                pnlCarLeft.Width -= 5
                pnlCarRight.Width -= 5
                pnlCarRight.Left += 5
            Else
                tmrDoor.Stop()
                currentDoorState = DoorState.Open
                pnlCarLeft.Width = 5
                pnlCarRight.Width = 5
                pnlCarRight.Left = CAR_WIDTH - 5
                UpdateDoorDisplay()
                SetStatus("Doors open at Floor " & currentFloor)
                tmrDoor.Interval = 800
                tmrDoor.Start()
            End If

        ElseIf currentDoorState = DoorState.Closing Then
            If pnlCarLeft.Width < halfW Then
                pnlCarLeft.Width += 5
                pnlCarRight.Width += 5
                pnlCarRight.Left -= 5
            Else
                tmrDoor.Stop()
                tmrDoor.Interval = 25
                currentDoorState = DoorState.Closed
                pnlCarLeft.Width = halfW
                pnlCarRight.Width = halfW
                pnlCarRight.Left = halfW
                UpdateDoorDisplay()
                SetStatus("Doors closed")
                ProcessNextRequest()
            End If

        ElseIf currentDoorState = DoorState.Open Then
            tmrDoor.Stop()
            tmrDoor.Interval = 25
            currentDoorState = DoorState.Closing
            UpdateDoorDisplay()
            tmrDoor.Start()
            SetStatus("Doors closing...")
        End If
    End Sub

    ' ========================================
    '  UI UPDATE HELPERS
    ' ========================================

    Private Sub UpdateFloorDisplay()
        Dim innerLabel = CType(lblFloorDisplay.Tag, Label)
        If innerLabel IsNot Nothing Then
            innerLabel.Text = currentFloor.ToString()
        End If
    End Sub

    Private Sub UpdateDirectionDisplay()
        Dim innerLabel = CType(lblDirection.Tag, Label)
        If innerLabel Is Nothing Then Return
        Select Case direction
            Case ElevatorDirection.MovingUp
                innerLabel.Text = ChrW(&H25B2) & " UP"
                innerLabel.ForeColor = CLR_UP
            Case ElevatorDirection.MovingDown
                innerLabel.Text = ChrW(&H25BC) & " DOWN"
                innerLabel.ForeColor = CLR_DOWN
            Case Else
                innerLabel.Text = ChrW(&H2014) & " IDLE"
                innerLabel.ForeColor = CLR_INACTIVE
        End Select
    End Sub

    Private Sub UpdateDoorDisplay()
        Select Case currentDoorState
            Case DoorState.Open
                lblDoorStatus.Text = ChrW(&H25CB) & " Doors: Open"
                lblDoorStatus.ForeColor = CLR_UP
            Case DoorState.Opening
                lblDoorStatus.Text = ChrW(&H25D0) & " Doors: Opening..."
                lblDoorStatus.ForeColor = CLR_ACCENT
            Case DoorState.Closing
                lblDoorStatus.Text = ChrW(&H25D1) & " Doors: Closing..."
                lblDoorStatus.ForeColor = CLR_DOWN
            Case Else
                lblDoorStatus.Text = ChrW(&H25CF) & " Doors: Closed"
                lblDoorStatus.ForeColor = CLR_DIM
        End Select
    End Sub

    Private Sub UpdateQueueDisplay()
        If lblQueueText Is Nothing Then Return
        If requestQueue.Count = 0 Then
            lblQueueText.Text = "None"
            lblQueueText.ForeColor = CLR_DIM
        Else
            Dim sorted = requestQueue.OrderBy(Function(f) f).Select(Function(f) "F" & f).ToList()
            lblQueueText.Text = String.Join("  " & ChrW(&H2192) & "  ", sorted)
            lblQueueText.ForeColor = CLR_ACCENT
        End If
    End Sub

    Private Sub UpdateFloorBadges()
        For i As Integer = 1 To 4
            If floorBadges(i) IsNot Nothing Then
                floorBadges(i).BackColor = If(i = currentFloor, CLR_ACCENT, Color.FromArgb(45, 45, 62))
            End If
        Next
    End Sub

    Private Sub SetStatus(msg As String)
        If lblStatus IsNot Nothing Then
            lblStatus.Text = msg
        End If
    End Sub

    Private Sub HighlightCallButton(floor As Integer, goingUp As Boolean)
        If goingUp AndAlso floor < 4 AndAlso callUpBtns(floor) IsNot Nothing Then
            callUpBtns(floor).BackColor = CLR_BTN_LIT
        End If
        If Not goingUp AndAlso floor > 1 AndAlso callDownBtns(floor) IsNot Nothing Then
            callDownBtns(floor).BackColor = CLR_BTN_LIT
        End If
    End Sub

    ' ========================================
    '  UTILITY FUNCTIONS
    ' ========================================

    Private Function GetCarTopForFloor(floor As Integer) As Integer
        Dim floorTop As Integer = (4 - floor) * FLOOR_HEIGHT
        Return floorTop + (FLOOR_HEIGHT - CAR_HEIGHT) \ 2
    End Function

    Private Sub PositionCarAtFloor(floor As Integer)
        currentFloor = floor
        pnlDoors.Top = GetCarTopForFloor(floor)
        Dim shaftW As Integer = pnlShaft.Width
        pnlDoors.Left = (shaftW - CAR_WIDTH) \ 2
    End Sub

    Private Sub StyleButton(btn As Button, bgColor As Color)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderColor = CLR_BORDER
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.MouseOverBackColor = CLR_BTN_HOVER
        btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 70, 90)
        btn.BackColor = bgColor
        btn.ForeColor = CLR_TEXT
        btn.Cursor = Cursors.Hand
    End Sub

    Private Function MakeSeparator(x As Integer, y As Integer, w As Integer) As Panel
        Dim sep As New Panel()
        sep.Location = New Point(x, y)
        sep.Size = New Size(w, 1)
        sep.BackColor = CLR_BORDER
        Return sep
    End Function

    Private Sub ResetSimulation()
        tmrMove.Stop()
        tmrDoor.Stop()
        tmrDoor.Interval = 25
        requestQueue.Clear()
        direction = ElevatorDirection.Idle

        pnlCarLeft.Width = CAR_WIDTH \ 2
        pnlCarRight.Width = CAR_WIDTH \ 2
        pnlCarRight.Left = CAR_WIDTH \ 2
        currentDoorState = DoorState.Closed
        PositionCarAtFloor(1)

        For i As Integer = 1 To 4
            If floorBtns(i) IsNot Nothing Then floorBtns(i).BackColor = CLR_BTN
            If callUpBtns(i) IsNot Nothing Then callUpBtns(i).BackColor = CLR_BTN
            If callDownBtns(i) IsNot Nothing Then callDownBtns(i).BackColor = CLR_BTN
            If upIndicators(i) IsNot Nothing Then upIndicators(i).ForeColor = CLR_INACTIVE
            If downIndicators(i) IsNot Nothing Then downIndicators(i).ForeColor = CLR_INACTIVE
        Next

        UpdateFloorDisplay()
        UpdateDirectionDisplay()
        UpdateDoorDisplay()
        UpdateQueueDisplay()
        UpdateFloorBadges()
        SetStatus("Reset complete - Idle")
    End Sub

End Class
