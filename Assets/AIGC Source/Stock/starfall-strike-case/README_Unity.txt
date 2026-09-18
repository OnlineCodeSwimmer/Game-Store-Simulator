STARFALL STRIKE - Unity-ready cartridge case

FILES
- starfall_strike_game_case.obj : Import directly into Unity.
- starfall_strike_game_case.mtl : OBJ material definitions.
- starfall_strike_game_case.glb : Self-contained glTF binary with embedded texture.
- Textures/starfall_strike_cover.png : Flat front-cover texture.

UNITY IMPORT
1. Drag this whole folder into the Unity Assets window.
2. Use the OBJ for Unity's built-in importer.
3. Keep the MTL and Textures folder beside the OBJ.
4. If your project has a glTF importer, you may use the GLB instead.
5. Add a BoxCollider in Unity if the case needs physics interaction.

MODEL
- Dimensions: approximately 0.116 x 0.170 x 0.012 meters including hinges.
- Coordinate system: Y up, Z front.
- Scale: 1 model unit = 1 meter.
- Objects: Case_Body, Hinges, Cover_Insert.
- Triangles: 386.
- Materials: Case_Blue, Cover_Print.

NOTES
- The case is modeled closed.
- The cover is a separate flat mesh, so it can be replaced without changing geometry.
- The blue material is slightly transparent in GLB. Unity's OBJ importer may require
  manually choosing a transparent shader if you want the same translucency.
