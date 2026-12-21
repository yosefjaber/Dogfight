Planetoon clean FBX export
==========================

Source: Planetoon.blend (do not edit in place; this export is from an in-memory copy)
Export: Planetoon_Clean.fbx
Preview: Planetoon_Clean_Preview.png

Why the old .blend/.fbx materials failed
----------------------------------------
The source used Blender shader nodes that FBX cannot represent:
- Material.002: Toon BSDF + Shader to RGB + Color Ramp
- Poliigon metal materials: Metallic BSDF
- Window materials: Glass BSDF (transmission)
- Material.003/004: Emission nodes
- Black: two Material Outputs
- The old Spitfire_normal.tga is broken (0x0 image, path outside the project)
- The only packed texture was a displacement/height map, not an FBX normal map

Unity's .blend importer is also just a wrapper around Blender's FBX exporter. It still
needs Blender installed and a supported Blender version, and it does not convert Blender
node graphs into Unity materials.

What this export contains
-------------------------
- 15 mesh objects only (Camera, Light and the Grease Pencil LineArt were excluded)
- All object scales applied (every object imports with scale 1)
- Static pose at frame 1 (landing gear down)
- Unity-friendly FBX axes: -Z forward, Y up, unit scale
- No animation, no cameras, no lights, no textures

Materials (simple Principled BSDF -> FBX -> Unity Lit)
------------------------------------------------------
Plane_Body_Dark          dark grey body
Plane_Trim_Black         near-black trim
Plane_Paint_RedMetal     red metal, metallic 1.0, roughness 0.357
Plane_Metal_Black        black metal, metallic 1.0, roughness 0.357
Plane_Glass              light blue-grey, alpha 0.35
Plane_Glass_Inner        light blue-grey, alpha 0.35
Plane_Detail_Black       dark detail
Plane_Black              extra dark material

Unity notes
-----------
- If materials import magenta/pink, the project is URP and the imported material shader
  is not URP Lit. Select the materials and use Universal Render Pipeline/Lit.
- Glass may import as opaque. Set Surface Type = Transparent and Base Color alpha ~0.35.
- For the metal materials set Metallic = 1 and Smoothness ~0.64 if not imported.
- The original toon shading is not preserved. Use a URP toon shader if you want it.
- The Grease Pencil outline is not in the FBX. Add an outline shader or post-process.
- The gear animation exists in Planetoon.blend (action Take 001, frames 1-36) but was
  not exported. Export a separate animated FBX if needed.
