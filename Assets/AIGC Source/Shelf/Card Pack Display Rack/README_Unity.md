# 封装卡包展示架（落地底柜版）

用于薄的封装卡包，不是游戏卡带或游戏盒。四列 × 五层，20 个卡槽。

## 尺寸假设

尚未收到实际卡包尺寸；暂按宽 7.5 cm、高 12 cm、厚 3.5 mm 制作。
实际产品若不同，应重新调整卡槽间距，不能视为已经适配。
卡槽净宽 8.1 cm，上架宽 34.2 cm，深 21.3 cm。
落地底柜高 95 cm，顶板 45 × 32.5 cm；整架约 0.450 × 1.248 × 0.332 m（宽、高、深）。
这些是游戏美术模型的设计尺寸，不是实际制造或承重认证。

## Unity

把 FBX、FBX.meta、所有 .mat 和 .mat.meta 一起放入新的 Assets 子目录。
拖入 Card_Pack_Display_Rack_4x5_With_Base.fbx，保持 Scale=(1,1,1)。
根节点在地面，正面朝 +Z。空节点 Card_Pack_Slots 提供 20 个摆放位置。
Product_Slots_Unity.json 给出 Unity 局部坐标和旋转，不再沿用游戏卡带 Prefab 的非等比缩放。
材质映射到项目 URP/Lit。透明效果为 Alpha 近似，与 Blender 折射渲染不完全一致。
未改动 Unity 场景，未接入库存、顾客和碰撞逻辑。

## 预览

预览中的 HERO CARDS 是临时封口包装示意，不使用游戏封面，不带塑料卡带壳。
它们仅在 Blender 源文件和预览图里，FBX 导出的是空展示架。
Rack_With_Card_Packs.png：整架预览；Card_Pack_Rack_Closeup.png：卡槽和封口包装近景。
Rack_Empty.png：空架。原来误做的游戏卡带版本没有覆盖。
