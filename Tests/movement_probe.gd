extends Node

# Замеры для лабы 8.2:
# 1) диагональ не быстрее оси (Input.GetVector нормализует длину до 1);
# 2) плавная камера не зависит от FPS (экспоненциальное сглаживание).
# Запуск: godot --headless res://Tests/MovementProbe.tscn

func _ready() -> void:
	_run()

func _run() -> void:
	var scene: Node = load("res://MainScene.tscn").instantiate()
	add_child(scene)
	for i in 5:
		await get_tree().physics_frame

	var player: CharacterBody2D = scene.get_node("Timmy_player")
	var camera: Camera2D = player.get_node("Camera2D")
	var spawn: Vector2 = player.global_position

	print("=== movement (speed and distance over 1s of physics) ===")
	var cases: Array = [["move_right"], ["move_right", "move_down"], ["move_left", "move_up"]]
	for c in cases:
		player.global_position = spawn
		for a in c:
			Input.action_press(a)
		await get_tree().physics_frame
		var speed: float = player.velocity.length()
		var start: Vector2 = player.global_position
		for i in 60:
			await get_tree().physics_frame
		var dist: float = player.global_position.distance_to(start)
		for a in c:
			Input.action_release(a)
		print("case=%s speed=%.1f px/s dist_1s=%.1f px" % [str(c), speed, dist])
		await get_tree().physics_frame

	print("=== sight cone (EnemyStanding) ===")
	var cyclops: CharacterBody2D = scene.get_node("Cyclops")
	print("sight_range=%.0f fov=%.0f" % [cyclops.get("SightRange"), cyclops.get("FovDeg")])
	player.global_position = cyclops.global_position + Vector2(-50, 0)
	await get_tree().physics_frame
	print("behind: CanSee=%s" % str(cyclops.CanSee(player)))
	player.global_position = cyclops.global_position + Vector2(50, 0)
	await get_tree().physics_frame
	print("front: CanSee=%s" % str(cyclops.CanSee(player)))
	player.global_position = cyclops.global_position + Vector2(140, 0)
	await get_tree().physics_frame
	print("front_far(140px): CanSee=%s" % str(cyclops.CanSee(player)))

	print("=== camera smoothing (initial offset 300 px, settle over 1s of frames) ===")
	for fps in [30, 144]:
		Engine.max_fps = fps
		camera.position = Vector2(300, 0)
		var acc := 0.0
		var frames := 0
		while acc < 1.0:
			await get_tree().process_frame
			acc += get_process_delta_time()
			frames += 1
		print("target_fps=%d frames=%d offset_after_1s=%.3f px" % [fps, frames, camera.position.length()])

	get_tree().quit()
