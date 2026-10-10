# 封装卡包宽柜展示架（6 列 × 5 层）
在真实 Blender 中重新建模，不是旧模型的简单拉伸。

柜体原生宽 0.68 m，整体高约 1.250 m，深约 0.440 m。
上架宽 0.596 m：比旧版柜体加宽约 51%，上架加宽约 74%，高度基本相同。
双门实体底柜，阶梯卡包槽 30 个。卡包假定 7.5 × 12 cm、厚 3.5 mm。
这些是游戏模型的设计假设，不是制造或承重认证。

## 当前 Unity 项目
FBX.meta 使用 ModelImporter globalScale=2，与用户场景中的旧货架导入倍率保持一致。
当前项目中尺寸约 1.36（宽）× 2.50（高）× 0.88（深）个 Unity 单位。
根节点位置在地面，正面朝 Unity +Z，实例保持 Scale=(1,1,1)。
FBX 自带 Card_Pack_Slots_6x5 / Slot_R01_C01 至 Slot_R05_C06。
Prefab 内的摆放节点已规范成 Unity 的 Y 向上坐标，卡包后倾 12°；优先用 Prefab 节点摆放。
原始 FBX 空节点保留 Blender 导出轴向，不要直接用其旋转摆放 Y 向上的商品。
Product_Slots_Unity.json 中坐标为 Unity 根节点局部坐标、导入倍率之前的米制值。

5 个 URP/Lit 材质，4704 个三角面。透明材质是 Alpha 近似，
与 Blender 预览的真实折射不同。没有接入库存、顾客、放货或碰撞脚本。
新版本放在独立文件夹，不覆盖原版或改动现有场景摆放。

## 源文件和预览
Card_Pack_Display_Rack_Wide_6x5.blend 是可编辑源文件；原先 Blender 场景保留。
Rack_Wide_With_Card_Packs.png 是真实模型渲染，彩色卡包仅为包装示意。
FBX 导出的只有空架、底柜和摆放节点，不含预览卡包和摄影棚。

