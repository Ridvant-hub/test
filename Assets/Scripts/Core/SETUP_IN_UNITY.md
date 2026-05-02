# Train Core Gameplay Setup

## 1) Scene basics
- Create a new 3D scene.
- Add `Plane` for ground, assign `Grass` texture/material.
- Build circular railway mesh around center point (or use any ring track).
- For all non-ground meshes assign `Main_texture`.

## 2) Train root
- Create empty object `TrainRoot` near track.
- Add `TrainController` to `TrainRoot`.
- Assign:
  - `Track Center`: empty object in track center.
  - `Cars Root`: `TrainRoot`.
  - `Locomotive Cabin Prefab`: prefab with `Locomotive_EU`.
  - `Carriage Prefab`: prefab with `Carriage_EU`.
  - `Front Door Point`: child transform near front door area of first car.
- Keep defaults:
  - `Initial Cars = 2`
  - `Max Cars = 5`
  - `Sway Amplitude = 2`

## 3) Input
- Create empty `InputController`.
- Add `HoldToMoveInput` and assign `TrainRoot`.
- Ensure scene has `EventSystem`.

## 4) Station + passengers
- Create object `Station` near track at one point.
- Add `PassengerStation`.
- Create child `SpawnAreaCenter` and assign it.
- Create multiple passenger prefabs from `G_Character_*` meshes.
- Add those prefabs into `Passenger Prefabs` list.
- Spawn is already configured as one passenger every 2 seconds, max 10.

## 5) Boarding loop
- Create empty `GameLoop`.
- Add `TrainGameLoop`.
- Assign `TrainRoot` and `Station`.
- Train boards only when stopped near station.

## 6) Camera
- Add `TrainCameraFollow` to `Main Camera`.
- Assign `target = TrainRoot`.
- Camera only translates (no rotation logic).

## 7) UI
- Create `Canvas`.
- Add top-left text for passengers and wagons.
- Add bottom button `Add Wagon`.
- Create `UIController` with `GameUIController`.
- Assign:
  - `Train`
  - `Passengers Text`
  - `Wagons Text`
  - `Add Wagon Button`

## Behavior covered
- Hold input -> train moves on circle; release -> stops.
- Station spawns random passenger every 2s (max 10 waiting).
- Stop near station -> passengers walk to train door and disappear inside.
- UI shows passenger count in train.
- Button adds wagons up to 5.
- Cars visuals:
  - first and last car use cabin prefab,
  - middle cars (if 3+) use non-cabin prefab.
- While moving, cars sway in snake pattern around Z axis with alternating phase.
- On stop, sway smoothly returns to zero.
