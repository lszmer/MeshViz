# VR Flying Controller Setup Instructions

This guide will help you set up VR flying movement in your Unity project so you can inspect your mesh with a VR headset.

## Overview

The VR Flying Controller allows you to:
- **Fly through the air/model** using the left thumbstick (forward/back, left/right relative to where you're looking)
- **Move up and down** using the right thumbstick Y axis
- **Look around** with your head (automatically handled by Unity XR)
- **Sprint** by holding the sprint button for faster movement

## Setup Steps

### 1. Add the VRFlyingController Component

1. Open your scene (`Assets/Scenes/SampleScene.unity`)
2. Find the **Camera Rig** GameObject in the hierarchy (named `[BuildingBlock] Camera Rig`)
3. Select the Camera Rig GameObject
4. In the Inspector, click **Add Component**
5. Search for and add **VR Flying Controller**

### 2. Configure the VRFlyingController

The component will automatically add a `CharacterController` if one doesn't exist. Configure the following:

#### Required Settings:

1. **Head Camera**: 
   - The script will try to auto-detect the head camera
   - If it doesn't find it automatically, locate the `CenterEyeAnchor` GameObject (usually under `TrackingSpace` in the Camera Rig)
   - Drag the `CenterEyeAnchor` transform into the **Head Camera** field

#### Input Actions:

2. **Move Action**:
   - Click the circle icon next to the field
   - Select **InputSystem_Actions** asset
   - Choose the **Move** action (this is already configured for left thumbstick)

3. **Vertical Move Action**:
   - Click the circle icon next to the field
   - Select **InputSystem_Actions** asset
   - Choose the **VerticalMove** action (this uses the right thumbstick Y axis)

4. **Sprint Action**:
   - Click the circle icon next to the field
   - Select **InputSystem_Actions** asset
   - Choose the **Sprint** action

#### Movement Settings (Optional):

- **Move Speed**: Default is 3.0 units/second. Adjust for faster/slower horizontal movement
- **Vertical Speed**: Default is 2.0 units/second. Adjust for faster/slower vertical movement
- **Sprint Multiplier**: Default is 2.0x. Adjust how much faster you move when sprinting

### 3. Configure CharacterController (if needed)

The script requires a `CharacterController` component, which is automatically added. You may want to configure it:

1. Select the Camera Rig GameObject
2. Find the **Character Controller** component
3. Adjust settings if needed:
   - **Center**: Usually keep at (0, 0, 0) or adjust based on your rig setup
   - **Radius**: Default 0.5 is usually fine
   - **Height**: Default 2.0 is usually fine
   - **Slope Limit**: Not critical for flying, but 45° is fine
   - **Step Offset**: Not critical for flying

**Important**: For flying movement, you may want to disable the CharacterController's collision detection. You can do this by:
- Setting the **Layer** of the Camera Rig to a layer that doesn't collide with anything, OR
- Simply ignore collisions (the CharacterController will still work for movement, just won't collide)

### 4. Verify Input System Setup

The Input System actions have already been configured:
- **Move**: Left thumbstick (`<XRController>/{Primary2DAxis}`)
- **VerticalMove**: Right thumbstick (`<XRController>/{Secondary2DAxis}`)
- **Sprint**: Trigger button (already configured)

### 5. Test in VR

1. **Build and Deploy** to your VR headset (Meta Quest, etc.)
2. **Put on the headset** and grab the controllers
3. **Test the controls**:
   - Push the **left thumbstick forward** to move forward
   - Push the **left thumbstick backward** to move backward
   - Push the **left thumbstick left/right** to strafe
   - Push the **right thumbstick up** to move up
   - Push the **right thumbstick down** to move down
   - **Hold the trigger** while moving to sprint
   - **Move your head** to look around (this works automatically!)

## Controls Summary

| Action | Input |
|--------|-------|
| Move Forward/Back | Left Thumbstick Y-axis |
| Strafe Left/Right | Left Thumbstick X-axis |
| Move Up | Right Thumbstick Up |
| Move Down | Right Thumbstick Down |
| Sprint | Hold Trigger while moving |
| Look Around | Move your head (automatic) |

## Troubleshooting

### Movement doesn't work
- Check that the **Head Camera** is assigned correctly
- Verify the **Input Actions** are assigned in the VRFlyingController component
- Make sure the **Input System** is enabled in Project Settings (Edit > Project Settings > Player > Active Input Handling: "Input System Package (New)" or "Both")

### Can't move up/down
- Verify the **VerticalMove** action is assigned
- Check that the right thumbstick is bound to the VerticalMove action in the Input System

### Movement feels too fast/slow
- Adjust the **Move Speed** and **Vertical Speed** values in the VRFlyingController component
- Adjust the **Sprint Multiplier** if sprinting is too fast

### Head tracking doesn't work
- Head tracking is handled automatically by Unity XR
- Make sure your VR headset is properly connected and the XR system is initialized
- Check that the OVRCameraRig or XR Origin is properly set up

## Technical Notes

- The movement is **relative to where you're looking** (head direction)
- Horizontal movement is **flattened** (no vertical component) so you move on a horizontal plane
- Vertical movement is **independent** and moves you straight up/down
- The CharacterController is used for smooth movement, but collisions can be disabled if needed
- Dynamic rendering happens automatically when you move your head - Unity XR handles this

## Next Steps

Once set up, you can:
- Adjust movement speeds to your preference
- Add your mesh to the scene to inspect it
- Customize the movement behavior by modifying the `VRFlyingController.cs` script

Enjoy flying through your mesh in VR! 🚀

