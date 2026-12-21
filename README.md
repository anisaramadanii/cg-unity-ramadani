# cg-unity-ramadani

Beauty Studio 3D – Computer Graphics Project

# Beauty Studio 3D

## Live Demo and Download

- [Play Beauty Studio 3D – WebGL](https://play.unity.com/en/games/a958b4e9-5695-4a19-a255-e02046e76fd7/beauty-studio-3d)
- [GitHub Release v1.0 – Windows Build](https://github.com/anisaramadanii/cg-unity-ramadani/releases/tag/v1.0)
- Demo Video: To be added.

## Team Information

- Anisa Ramadani – Student ID: 1008336
- Rumejsa Ramadani – Student ID: 1008499
- Course: Computer Graphics
- University: International Balkan University
- Semester: Winter Semester 2026/2027
- Lecturer: Asst. Amra Abazi
- Unity Version: Unity 6.3 LTS (6000.3.26f1)
- Render Pipeline: Universal Render Pipeline (URP)
- Programming Languages: C# and HLSL

## Project Description

Beauty Studio 3D is an interactive cosmetic showroom developed in Unity. The project presents three main cosmetic products: lipstick, perfume and face cream. Users can select products, change their colors and switch between perspective and orthographic camera projections. The showroom includes a custom Blender model, procedural geometry and animated textures. Custom shaders, realistic lighting, shadows and reflection probes improve the visual appearance. An animated humanoid character, physics simulation and golden particle effects make the environment more interactive. The application also includes a main menu, controls panel, background music and sound effects. The main goal is to demonstrate computer graphics concepts in a simple and interactive real-time application.

## Screenshots

### Final Studio

![Final Studio](Docs/Screenshots/SC35_FinalBeautyStudio.png)

### Main Menu

![Main Menu](Docs/Screenshots/BeautyStudio3D_Thumbnail.png)

### Procedural Mesh

![Procedural Mesh](Docs/Screenshots/SC06_ProceduralMesh.png)

### Blender Model and UV Mapping

![Blender UV Mapping](Docs/Screenshots/SC08_Blender_UVMapping.png)

### Custom Blinn-Phong Shader

![Blinn-Phong Shader](Docs/Screenshots/SC14_BlinnPhongShader.png)

### PBR Texture Mapping

![PBR Texture Mapping](Docs/Screenshots/SC24_PBRTextureMapping.png)

### Character Animation and Blend Tree

![Animator Blend Tree](Docs/Screenshots/SC29_AnimatorBlendTree.png)

## Animated Demonstration

![Beauty Studio 3D Demo](Docs/BeautyStudio3D_FullDemo.gif)

## Controls

| Input             | Action                            |
| ----------------- | --------------------------------- |
| Left Mouse Button | Select a cosmetic product         |
| C                 | Change the selected product color |
| P                 | Switch camera projection          |
| F                 | Activate powder compact physics   |
| 1                 | Character idle animation          |
| 2                 | Character walking animation       |
| 3                 | Character running animation       |
| START             | Enter the showroom                |
| CONTROLS          | Display instructions              |
| BACK              | Return to the main menu           |
| RESTART           | Restart the application           |

## Computer Graphics Requirements Mapping

All implemented features are located in the BeautyStudio scene.

### 3.1 Transformations

| Requirement                           | Implementation                                     | Explanation                                                         |
| ------------------------------------- | -------------------------------------------------- | ------------------------------------------------------------------- |
| Transform hierarchy [M]               | Perfume > PerfumeCapGroup > PerfumeCap             | Demonstrates parent, child and grandchild transformations.          |
| Scripted transformations [M]          | BezierOrb, BezierMovement.cs, OrbTransformation.cs | The orb moves, rotates and changes scale over time.                 |
| Quaternion rotation [M]               | OrbTransformation.cs                               | Quaternion.Slerp provides smooth rotation.                          |
| Camera projection [M]                 | Main Camera, CameraProjection.cs                   | The P key switches between perspective and orthographic projection. |
| MVP explanation [M]                   | Main Camera and custom shaders                     | Model, View and Projection transformations are explained below.     |
| Vertex displacement shader [B]        | Not implemented                                    | Optional feature.                                                   |
| Manual vector-based follow camera [B] | Not implemented                                    | Optional feature.                                                   |

### 3.2 Modeling

| Requirement               | Implementation                                 | Explanation                                                                              |
| ------------------------- | ---------------------------------------------- | ---------------------------------------------------------------------------------------- |
| Custom Blender model [M]  | Lipstick_Blender, Lipstick.blend, Lipstick.fbx | A custom lipstick model was created in Blender and imported into Unity.                  |
| Procedural mesh [M]       | ProceduralPlatform, ProceduralPlatformMesh.cs  | A hexagonal platform is generated using vertices, triangles, normals and UV coordinates. |
| Bezier curve [M]          | BezierOrb, BezierPath, BezierMovement.cs       | A decorative orb moves along a cubic Bezier curve.                                       |
| CSG or sculpted model [B] | Not implemented                                | Optional feature.                                                                        |
| Voxel terrain or LOD [B]  | Not implemented                                | Optional feature.                                                                        |

### 3.3 Texture Mapping

| Requirement                     | Implementation                       | Explanation                                                                 |
| ------------------------------- | ------------------------------------ | --------------------------------------------------------------------------- |
| UV unwrapping and texturing [M] | Lipstick_Blender, LipstickTexture.cs | The Blender model is UV-unwrapped and uses a procedural texture.            |
| PBR texture maps [M]            | Floor, M_FloorTextured               | Albedo, normal and metallic/smoothness maps are generated using C# scripts. |
| Texture tiling and offset [M]   | FloorTextureGenerator.cs             | Floor texture tiling repeats the tile pattern across the surface.           |
| Animated UV effect [M]          | ProceduralPlatform, AnimatedUV.cs    | Texture offset changes over time to animate the golden stripes.             |
| Procedural texture [M]          | CheckerPanel, ProceduralChecker.cs   | A checkerboard texture is generated programmatically.                       |
| Panoramic skybox [M]            | M_PanoramicSkybox                    | An HDR panoramic environment is used as the studio background.              |
| Render Texture [B]              | Not implemented                      | Optional feature.                                                           |
| Decals or texture blending [B]  | Not implemented                      | Optional feature.                                                           |

### 3.4 Shading

| Requirement                     | Implementation                    | Explanation                                                                     |
| ------------------------------- | --------------------------------- | ------------------------------------------------------------------------------- |
| Two custom shaders [M]          | BlinnPhong.shader, Fresnel.shader | Two custom HLSL shaders demonstrate different shading techniques.               |
| Custom lighting model [M]       | PerfumeCap, M_BlinnPhong          | Lambert diffuse and Blinn-Phong specular lighting are calculated in the shader. |
| Normal mapping [M]              | Floor, FloorNormalMap.cs          | A procedural normal map simulates small surface details.                        |
| Emissive material [M]           | EmissiveStrip, M_Emissive         | An emissive material creates a decorative glowing light strip.                  |
| Advanced shading techniques [B] | Not implemented                   | Optional feature.                                                               |
| Shading comparison toggle [B]   | Not implemented                   | Optional feature.                                                               |

### 3.5 Rendering

| Requirement                       | Implementation                                   | Explanation                                                                                                                     |
| --------------------------------- | ------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------- |
| Three light types [M]             | Directional Light, StudioLight, PerfumeSpotLight | Directional, point and spot lighting illuminate the showroom.                                                                   |
| Real-time shadows [M]             | Directional Light, PerfumeSpotLight              | Soft shadows and adjusted shadow bias improve rendering quality.                                                                |
| Baked and mixed lighting [M]      | Lighting Settings, StudioLightProbes             | Baked indirect lighting and light probes improve scene illumination.                                                            |
| Reflection probe [M]              | StudioReflectionProbe                            | Captures the surrounding environment for reflective materials.                                                                  |
| Linear color space [M]            | Player Settings                                  | Lighting calculations use linear color space.                                                                                   |
| Post-processing [M]               | StudioPostProcessing, Main Camera                | Bloom, ACES tonemapping and FXAA improve the final image.                                                                       |
| Raycasting [M]                    | Main Camera, ProductSelection.cs                 | Physics.Raycast detects products selected by the mouse.                                                                         |
| Rendering performance [M]         | Main Camera, Occlusion Culling                   | Camera clipping and occlusion culling configured. WebGL reached 58.3 FPS in a Chrome test. Tested in Chrome, Edge, and Firefox. |
| Advanced post-processing [B]      | Not implemented                                  | Optional feature.                                                                                                               |
| In-app performance debug menu [B] | Not implemented                                  | Optional feature.                                                                                                               |

### 3.6 Animation and Simulation

| Requirement             | Implementation                                         | Explanation                                                           |
| ----------------------- | ------------------------------------------------------ | --------------------------------------------------------------------- |
| Keyframe animation [M]  | AnimatedDiamond, DiamondFloat.anim                     | A looping floating animation uses non-linear easing curves.           |
| Rigged character [M]    | StudioAssistant                                        | A humanoid character uses a skeletal rig and Animator.                |
| Blend Tree [M]          | StudioAssistantController, StudioAssistantAnimation.cs | A Speed parameter blends idle, walk and run animations.               |
| Physics simulation [M]  | PowderCompact, PowderPhysics.cs                        | Rigidbody, gravity, colliders and an impulse force simulate movement. |
| Collision events [M]    | PowderPhysics.cs                                       | OnCollisionEnter detects collision with the powder tray.              |
| Particle system [M]     | PerfumeSparkles                                        | Golden particles create a decorative effect around the perfume.       |
| Inverse kinematics [B]  | Not implemented                                        | Optional feature.                                                     |
| Advanced simulation [B] | Not implemented                                        | Optional feature.                                                     |

### 3.7 Interaction and Application

| Requirement               | Implementation                  | Explanation                                                       |
| ------------------------- | ------------------------------- | ----------------------------------------------------------------- |
| Input System [M]          | Interaction scripts             | Keyboard and mouse input control the application.                 |
| Start menu [M]            | StudioCanvas, MainMenuPanel     | Provides access to the showroom.                                  |
| Controls panel [M]        | ControlsPanel                   | Displays keyboard and mouse instructions.                         |
| Restart functionality [M] | StudioUIManager.cs              | Allows the application to restart.                                |
| Audio [M]                 | StudioMusic, StudioSoundEffects | Background music and button sound effects improve the experience. |

## Technical Explanations

### Model-View-Projection (MVP)

The Model matrix transforms an object's local coordinates into world coordinates.

The View matrix transforms world coordinates into the camera's coordinate system.

The Projection matrix transforms camera-space coordinates into clip space using perspective or orthographic projection.

The complete transformation is:

P_clip = Projection × View × Model × P_local

In Beauty Studio 3D, this process determines how the cosmetic products and other 3D objects appear on the screen.

### Quaternions and Gimbal Lock

Quaternions represent rotations without relying on three separate Euler rotation axes. Euler angles can experience gimbal lock when two rotation axes become aligned.

Quaternion.Slerp is used in OrbTransformation.cs to interpolate smoothly between rotations. Quaternion-based rotation avoids the Euler-angle singularity associated with gimbal lock.

### Procedural Mesh

The hexagonal platform is generated using Unity's Mesh API. Vertices define its shape, triangles connect the vertices, normals determine surface orientation and UV coordinates control texture placement.

### Cubic Bezier Curve

The decorative orb follows a cubic Bezier curve defined by four control points.

B(t) = (1-t)^3 P0 + 3(1-t)^2 t P1 + 3(1-t)t^2 P2 + t^3 P3

The parameter t changes over time to produce smooth movement along the curve.

### Texture Filtering and Mipmapping

Bilinear filtering provides smoother texture sampling by interpolating neighboring texels. Point filtering is used for the procedural checkerboard to preserve sharp edges.

Mipmaps provide smaller versions of a texture for distant rendering, reducing aliasing and improving texture sampling.

The panoramic HDR texture uses bilinear filtering and generated mipmaps.

### Blinn-Phong Lighting

The custom Blinn-Phong shader combines ambient, diffuse and specular lighting.

Diffuse = max(dot(N, L), 0)

H = normalize(L + V)

Specular = pow(max(dot(N, H), 0), Shininess)

N is the surface normal, L is the light direction, V is the view direction and H is the halfway vector.

This shader is applied to the perfume cap.

### Fresnel Effect

The Fresnel shader creates a brighter rim when the surface is viewed at a grazing angle.

Fresnel = pow(1 - saturate(dot(N, V)), RimPower)

This effect is applied to the decorative Bezier orb.

### Physically Based Rendering

The floor material uses an albedo map for surface color, a normal map for simulated surface detail and a metallic/smoothness map for material response to lighting.

### Performance Optimization

The camera uses a near clipping plane of 0.3 and a far clipping plane of 30.

Occlusion culling is enabled to reduce unnecessary rendering.

During final testing, the Unity Editor displayed approximately 83 FPS in one measurement. This is an Editor measurement, not a WebGL benchmark.

The WebGL build was tested in Google Chrome, Microsoft Edge, and Mozilla Firefox. During a Chrome performance test, the browser reported 58.3 FPS, exceeding the target of 30 FPS in that measurement. Performance may vary depending on hardware, browser, and system workload.

**WebGL Performance Test – 58.3 FPS**

![WebGL Performance Test](Docs/Screenshots/SC36_WebGL_Performance.png)

## How to Run

### WebGL

1. Open the Unity Play link.
2. Click Play.
3. Wait for the application to load.
4. Click START.

### Windows Build

1. Open GitHub Release v1.0.
2. Download BeautyStudio3D_v1.0_Windows.zip.
3. Extract the complete ZIP archive.
4. Open the executable file.
5. Click START.

Use Alt + F4 to close the Windows application.

### Unity Editor

1. Install Unity Hub and Unity 6.3 LTS (6000.3.26f1).
2. Install Git and Git LFS.
3. Clone the GitHub repository.
4. Run git lfs pull if required.
5. Open the project through Unity Hub.
6. Open Assets/Scenes/BeautyStudio.unity.
7. Press Play.

### Building the Project

1. Open File > Build Profiles.
2. Select Windows or Web.
3. Switch to the selected platform.
4. Ensure the BeautyStudio scene is enabled.
5. Select Build or Build And Run.
6. Save the build outside the GitHub repository.

## Version Control

The project uses GitHub for version control.

- Repository: cg-unity-ramadani
- Official Unity .gitignore
- Git LFS for large binary assets
- Visible Meta Files
- Force Text asset serialization
- More than 20 meaningful development commits
- Release v1.0 with a Windows build
- Public WebGL version published through Unity Play

## Team Contribution

Both team members collaborated using a shared development environment on Anisa's laptop. GitHub commits were managed through Anisa's GitHub account.

The following division describes the planned presentation and defense responsibilities.

### Anisa Ramadani

- Transformations, quaternions and MVP
- Custom Blinn-Phong and Fresnel shaders
- Blender lipstick modeling
- Product selection and color customization
- Studio design and scene creation
- User interface and controls
- Audio system

### Rumejsa Ramadani

- Procedural mesh generation
- Cubic Bezier curve
- Texture mapping and PBR materials
- Lighting, rendering and reflection probes
- Keyframe and character animations
- Physics and collision events
- Particle system
- Post-processing and panoramic skybox

### Shared Responsibilities

- Project development and testing
- GitHub repository management
- WebGL and Windows builds
- Project documentation
- Presentation preparation

Rumejsa Ramadani completed the final WebGL functional testing and documented the results in [Final Test Report](Docs/Final_Test_Report.md).

## Credits and Licenses

### External Assets

| Asset                                 | Source                                                                      | License                 |
| ------------------------------------- | --------------------------------------------------------------------------- | ----------------------- |
| Elizabeth character and animations    | [Adobe Mixamo](https://www.mixamo.com/)                                     | Adobe Mixamo terms      |
| Brown Photostudio 02 HDRI             | [Poly Haven](https://polyhaven.com/a/brown_photostudio_02)                  | CC0                     |
| Warm_UI_Click_6 by SignatureSoundsOrg | [Freesound](https://freesound.org/people/SignatureSoundsOrg/sounds/883407/) | CC0                     |
| Peaceful Piano Loop by archtects | [Freesound](https://freesound.org/people/archtects/sounds/577461/) | CC0 |

### Tools and Packages

- Unity 6.3 LTS
- Universal Render Pipeline
- Unity Input System
- TextMesh Pro
- Unity WebGL Publisher
- Blender 5.3.1
- Visual Studio
- Visual Studio Code
- Git and GitHub Desktop
- Git LFS

Unity packages are used under their applicable package license terms.

### Learning Resources

- [Unity Documentation](https://docs.unity3d.com/)
- [Blender Documentation](https://docs.blender.org/)
- [GitHub Documentation](https://docs.github.com/)

## AI Tool Disclosure

ChatGPT was used as an AI assistant for project planning, technical guidance, C# and HLSL code assistance, debugging, documentation and preparation for the project defense.

The team implemented and tested the project in Unity and is responsible for understanding and explaining the code, shaders and computer graphics concepts during the presentation.

## Project Status

- Unity project implemented
- Windows build created and tested
- WebGL build published on Unity Play
- Public link tested in incognito mode
- GitHub Release v1.0 published
- Screenshots and animated demonstration prepared
- Final documentation and presentation in progress

---

Beauty Studio 3D

Developed by Anisa Ramadani and Rumejsa Ramadani.

Computer Graphics – International Balkan University

Winter Semester 2026/2027

## Demo Video

[Watch the full project demonstration (2:41)](https://drive.google.com/file/d/1M3MV9g_bo9t75YGU29g3pjKmfGk7khZJ/view?usp=sharing)
