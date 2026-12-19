extends Control


var gui_display_request

@onready var show_hide_imgui_windows_toggle_button: Button = %ShowHideImGuiWindowsToggleButton
@onready var exit_game_button: Button = %ExitGameButton


func _init():
	visible = false


func _ready():
	show_hide_imgui_windows_toggle_button.pressed.connect(
			_on_show_hide_imgui_windows_toggle_button_pressed
	)
	exit_game_button.pressed.connect(_on_exit_game_button_pressed)

	_update_show_hide_imgui_windows_toggle_button_text()


func _process(_delta):
	if Engine.is_editor_hint(): return
	if not Input.is_action_just_pressed(&"escape_menu"): return

	_toggle_between_show_or_hide_escape_menu()


func _toggle_between_show_or_hide_escape_menu():
	if not gui_display_request:
		gui_display_request = GUIDisplayRequest.new()
		GameState.AddDisplayGUIRequest(gui_display_request)

		visible = true
	else:
		GameState.RemoveDisplayGUIRequest(gui_display_request)
		gui_display_request = null

		visible = false


func _toggle_between_show_and_hide_imgui_windows():
	if GameState.HideImGuiWindows:
		GameState.HideImGuiWindows = false
	else:
		GameState.HideImGuiWindows = true

	_update_show_hide_imgui_windows_toggle_button_text()


func _update_show_hide_imgui_windows_toggle_button_text():
	if GameState.HideImGuiWindows:
		show_hide_imgui_windows_toggle_button.text = "Show ImGui Window(s)"
	else:
		show_hide_imgui_windows_toggle_button.text = "Hide ImGui Window(s)"


func _on_show_hide_imgui_windows_toggle_button_pressed():
	_toggle_between_show_and_hide_imgui_windows()


func _on_exit_game_button_pressed():
	get_tree().quit()
