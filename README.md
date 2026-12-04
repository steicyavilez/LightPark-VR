# Light Park

## Project Title and Description 

**Project Title: Light Park**

Light Park is a short visual reality (VR) game developed with Unity for Meta Quest. In this game, players must collect three glowing leaves in a nighttime park environment. However, they only haves 20 seconds to collect all three leaves before time runs out.

The experience includes interactivity, collision detection, and a user interface (UI) that displays the remaining time and the number of collectible objects within a radius of 12.8 units, the object automatically disappears and the collection counter increases by one. 

The park is enclosed by four brick walls and features trees, streetlights, trash bins, benches, rocks, and fountain, in addition to the three collectible leaves. The Project also includes a start menu, credits screen, Game Over and You Win panels, and object counter, and a countdown timer.

## Technologies Used

The following technologies and tools were used to develop this Project:

- **Unity 6.3 LTS (6000.3.6f1):** Game development engine.
- **XR Interaction Toolkit:** VR interaction framework, including Oculus Touch and Meta Quest Touch Plus controller profiles.
- **Android Build Support:** IL2CPP, ARM64, and Minimum API Level 29.
- **UGUI:** User interface development.
- **Particle Systems:** Visual effects.
- **Point Lights:** Lighting and visual effects.
- **Blender:** 3D model creation.
- **Adobe Illustrator:** 2D user interface design.
- **Pixabay:** Audio effects.
- **Visual Studio 2022:** C# scrip development and XML documentation comments in English.
- **GitHub:** Source code hosting and version control.

## How to Build and Install the APK 

To build and install the APK file, follow these instructions:

1. Download or install Unity version **600.3.6f1**, including the Android Build Support module.
2. Colne or download this GitHub repository.
3. Open the Project in Unity. Select **Add**, choose whether to open the Project form your local disk (if downloaded) or from the repository (if cloned), and click **Open**. Make sure the selected platform is **Android** and that you are using Unity version 6000.3.6f1
4. Verify that the Project contains the following elements: the **Scenes** folder with the `light park` and `MenuInicio` scenes, as well as the required 3D models, audio files, scripts, and camera.
5. In **Player settings**, verify the following configuration: Minimum API Level: 29, Scripting Backend: IL2CPP and Target Architectures: ARM64.
6. Go to **Project Settings > XR Plug-in Management > Android** and enable OpenXR. Also, add the Oculus Touch controller profile and enable Meta Quest support.
7. Click **Build** to generate the APK file. Save it in your preferred destination folder using the name `lightpark.apk`.
8. Enable Developer Mode on your Meta Quest headset. Connect it to your computer using a USB cable and install the APK using the Android Debug Bridge (ADB) with the following command: `adb install LightPark.apk`

**APK Download**

The compiled Android application (APK) is available through the following Google Drive link: https://drive.google.com/drive/folders/1INdrHNOSOOIV-XKar3WKXmlcpeZp2nO4?usp=sharing 

## Known Issues and Future Improvements

**Known Issues**

- The APK can be built and installed successfully; however, it has not been tested on physical Meta Quest hardware. Therefore, frame rate and user comfort have not yet been verified, as the game was tested only in the Unity Editor.
- Collectible objects are collected only when the camera enters a radius of 12.8 units around them. Collection through controller grabbing is not currently supported.
- XR Started Assets and XR Hands caused build errors during development. Therefore, these packages were removed to allow the game to compile and run.
- **Active Input Handling** is currently set to **Both**. Unity issued a warning indicating that this configuration is not compatible with Android.

**Future Improvements**

The following improvements are planned for future versions:

- Restore controller-based interaction using XR Grab Interactor and XR Ray Interactor to allow players to collect objects using VR controllers. 
- Improve visual and sound effects.
- Introduce new challenges and gameplay elements.
- Review that game, identify potential issues, and fix errors that may arise during development.
- Bake lightmaps to improve lighting performance. 
Test the game's performance on a physical Meta Quest headset using the Unity Profiler.

## AI Tools Used

**Claude (Anthropic)** was used as coding assistant and troubleshooting tool throughout the development process.

It was used to: 

- Generate the initial versions of the `GameManager` and `ObjetoRecolectable` scripts.
- Explain Unity Console errors related to UI Canvas, IL2CPP/NDK, and Gradle build failures.
- Assist with reviewing and debugging Unity scripts.
- Provide support with the development and configuration of the user interfaces (UI).
