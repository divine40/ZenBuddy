ZenBuddy AR 
ZenBuddy is a mobile AR micro-experience designed to bring a moment of calm and focus to your real-world space. It's not a game, but a "digital toy" that lets you place a 3D companion like a dog, cat and a horseon ur plane.
This project was built as a portfolio piece to demonstrate our skills in Unity, AR Foundation, and custom 3D animation.
 Demo Video
https://drive.google.com/file/d/1dN2kr1-uitA4fr0PV2nQcqG_U0fWXmpI/view?usp=sharing 
 Key Features
1. AR Plane Detection: Scans and detects real-world horizontal surfaces (floors, tables).
2. Tap-to-Place: A simple, single-tap gesture places the ZenBuddy companion into your environment.
3. Interactive Response:Tapping the animal triggers a custom "response" animation, details about the animal and a sound effect.
4. Cross-Platform:Built with AR Foundation to support ARCore (Android)
 Built With
1. Game Engine: Unity
2. AR Framework: AR Foundation
Key Unity Packages:
 1.  ARCore XR Plug-in
 2.  Unity's new Input System
Languages: C#


 Contributors

1. Akunyiba Chindalu
2. Taiwo  Adegboyega
---

 Setup and Build Instructions

To build and run this project, you will need Unity and a compatible AR-ready mobile device.

1. Clone the Repository
2. Open in Unity Hub: Open the project in a compatible Unity Editor version.
3.  Install Packages:If any packages are missing, open the Package Manager and install:
    * AR Foundation
    * ARCore XR Plug-in
4.  Set Input System: Go to Edit > Project Settings > Player. Under Other Settings, set Active Input Handling to "Both".
5.  Build Settings:
    * Go to File > Build Settings.
    * Switch the platform to either Android.
    * For Android. You may need to ensure Vulkan is not the primary Graphics API (remove it) and OpenGLES3 is used.
6.  Connect Device: Connect your phone via USB.
7.  Build and Run: Click "Build and Run" to deploy the app to your device.
