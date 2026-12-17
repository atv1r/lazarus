using UnityEngine;

namespace Lazarus
{
    // Планировки домов и расстановка мебели. Вспомогательные методы — в HouseBuilder.cs.
    public static partial class HouseBuilder
    {
        // =====================================================================
        //  Коттедж: компактный дом с двускатной крышей, крыльцом и уютной гостиной
        // =====================================================================
        private static void BuildCottage(Ctx c)
        {
            c.width = 10.6f; c.d = 8.6f; c.h = 3.0f;
            c.wall = c.M.Wall(0);
            c.trim = c.M.Colored(new Color(0.9f, 0.88f, 0.82f));
            c.roofMat = c.M.Roof;
            float w = c.width, d = c.d, top = FloorY + c.h;
            Transform h = c.house;

            Foundation(c);

            Wall(c, h, true, d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-3.35f, 1.5f), DoorOpening(0f, 1.16f), Window(3.35f, 1.5f) });
            Wall(c, h, true, -d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-2.6f, 1.5f), Window(2.6f, 1.5f) });
            Wall(c, h, false, -w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(-1.5f, 1.4f), Window(1.7f, 1.2f) });
            Wall(c, h, false, w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(-0.8f, 1.5f), Window(1.8f, 1.1f) }, 100f, false);

            GableRoof(c, h, w, d, top, 2.15f, c.roofMat, true);
            Chimney(c, h, -w * 0.24f, -d * 0.2f, top, 2.0f);
            Porch(c, h, d, 3.9f, 1.7f, 2.78f);

            ExteriorLamp(c, h, 0.92f, 2.42f, d * 0.5f + 0.18f, 0f);
            FlowerBox(c, h, -3.35f, 0.92f, d * 0.5f + 0.28f);
            FlowerBox(c, h, 3.35f, 0.92f, d * 0.5f + 0.28f);

            // Гостиная (справа) и спальня (слева сзади).
            HouseFurniture.TV(c.w, h, 2.9f, 3.55f, 180f);
            HouseFurniture.Sofa(c.w, h, 2.9f, 1.25f, 0f);
            HouseFurniture.Rug(c.w, h, 2.9f, 2.45f, 0f, 2.8f, 1.8f);
            HouseFurniture.FloorLamp(c.w, h, 4.45f, 3.3f);
            HouseFurniture.Plant(c.w, h, 4.5f, 0.55f);
            HouseFurniture.Bed(c.w, h, -3.5f, -2.65f, 180f);
            HouseFurniture.Wardrobe(c.w, h, -4.68f, -0.2f, 90f);
            HouseFurniture.Kitchen(c.w, h, 2.55f, -3.72f, 0f, 2.6f);
            HouseFurniture.Fridge(c.w, h, 4.62f, -3.55f, -90f);
            HouseFurniture.Table(c.w, h, 0.75f, -2.75f, 0f, 1.6f, 0.9f);
            HouseFurniture.Chair(c.w, h, 0.75f, -2.05f, 180f);
            HouseFurniture.Chair(c.w, h, 0.75f, -3.42f, 0f);
            HouseFurniture.Bookshelf(c.w, h, -4.17f, 2.45f, 90f);
            HouseFurniture.Painting(c.w, h, new Vector3(0.25f, 2.15f, -d * 0.5f + 0.15f), 0f, 0);
            HouseFurniture.Crate(c.w, h, -4.35f, 3.4f, 14f);
            HouseFurniture.Barrel(c.w, h, 4.55f, -0.75f, true);

            Spot(c, 0.75f, 0.95f, -2.75f);
            Spot(c, 2.55f, 1.08f, -3.72f);
            Spot(c, 2.9f, 0.74f, 3.45f);
            Spot(c, 2.9f, 0.78f, 1.25f);
            Spot(c, -3.5f, 0.75f, -2.65f);
            Spot(c, -4.35f, 0.18f, 3.4f, true);
            Spot(c, 4.3f, 0.18f, 1.7f, true);
            Spot(c, 0.0f, 0.18f, 1.9f, true);
        }

        // =====================================================================
        //  Семейный дом: вытянутый, с двумя окнами на фасаде и задней дверью
        // =====================================================================
        private static void BuildFamily(Ctx c)
        {
            c.width = 14.6f; c.d = 10.0f; c.h = 3.05f;
            c.wall = c.M.Wall(3);
            c.trim = c.M.Colored(new Color(0.9f, 0.89f, 0.84f));
            c.roofMat = c.M.Colored(new Color(0.24f, 0.25f, 0.28f));
            float w = c.width, d = c.d, top = FloorY + c.h;
            Transform h = c.house;
            Material shutter = c.M.Colored(new Color(0.2f, 0.32f, 0.38f));

            Foundation(c);

            Wall(c, h, true, d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-5.4f, 1.2f), Window(-3.0f, 1.9f), DoorOpening(0f, 1.2f), Window(3.0f, 1.9f), Window(5.4f, 1.2f) });
            Wall(c, h, true, -d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-4.4f, 1.8f), Window(0f, 1.8f), Window(4.4f, 1.8f) });
            Wall(c, h, false, -w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(-2.2f, 1.6f), Window(2.2f, 1.6f) });
            Wall(c, h, false, w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { DoorOpening(-2.6f, 1.05f), Window(2.4f, 1.5f) }, 100f, false);

            Shutters(c, h, d * 0.5f + 0.09f, 3.0f, 1.9f, shutter);
            Shutters(c, h, d * 0.5f + 0.09f, -3.0f, 1.9f, shutter);
            GableRoof(c, h, w, d, top, 2.5f, c.roofMat, true);
            Chimney(c, h, w * 0.28f, -d * 0.22f, top, 2.3f);
            Porch(c, h, d, 5.2f, 1.8f, 2.8f);

            ExteriorLamp(c, h, 1.15f, 2.48f, d * 0.5f + 0.18f, 0f);
            ExteriorLamp(c, h, -1.15f, 2.48f, d * 0.5f + 0.18f, 0f);
            FlowerBox(c, h, 3.0f, 0.97f, d * 0.5f + 0.28f);
            FlowerBox(c, h, -3.0f, 0.97f, d * 0.5f + 0.28f);

            // Левая половина — спальня и обеденный уголок.
            HouseFurniture.Bed(c.w, h, -5.2f, -2.8f, 180f);
            HouseFurniture.Wardrobe(c.w, h, -6.72f, 0.8f, 90f);
            HouseFurniture.Bookshelf(c.w, h, -2.35f, -4.62f, 0f);
            HouseFurniture.Table(c.w, h, -4.9f, 2.55f, 0f, 1.8f, 1.0f);
            HouseFurniture.Chair(c.w, h, -4.9f, 1.75f, 180f);
            HouseFurniture.Chair(c.w, h, -4.9f, 3.35f, 0f);
            HouseFurniture.Chair(c.w, h, -6.15f, 2.55f, 90f);
            HouseFurniture.Chair(c.w, h, -3.65f, 2.55f, -90f);
            HouseFurniture.FloorLamp(c.w, h, -6.65f, 4.15f, true);

            // Правая половина — гостиная и кухня.
            HouseFurniture.TV(c.w, h, 3.2f, 4.3f, 180f);
            HouseFurniture.Sofa(c.w, h, 3.2f, 1.2f, 0f);
            HouseFurniture.Rug(c.w, h, 3.2f, 2.75f, 0f, 3.1f, 2.0f);
            HouseFurniture.FloorLamp(c.w, h, 6.45f, 4.2f, false);
            HouseFurniture.Kitchen(c.w, h, 3.9f, -3.85f, 0f, 3.0f);
            HouseFurniture.Fridge(c.w, h, 6.5f, -4.35f, 0f);
            HouseFurniture.Plant(c.w, h, 1.2f, 4.25f);
            HouseFurniture.Crate(c.w, h, 6.6f, 0.15f, 12f, 0.74f);
            HouseFurniture.Painting(c.w, h, new Vector3(w * 0.5f - 0.18f, 2.15f, 4.0f), -90f, 1);
            HouseFurniture.Painting(c.w, h, new Vector3(-w * 0.5f + 0.18f, 2.15f, 4.0f), 90f, 2);

            Spot(c, -4.9f, 0.95f, 2.55f);
            Spot(c, 3.9f, 1.08f, -3.85f);
            Spot(c, 3.2f, 0.74f, 4.3f);
            Spot(c, 3.2f, 0.78f, 1.2f);
            Spot(c, -5.2f, 0.75f, -2.8f);
            Spot(c, -6.4f, 0.18f, 4.1f, true);
            Spot(c, 6.1f, 0.18f, -2.0f, true);
            Spot(c, 1.3f, 0.18f, 3.7f, true);
            Spot(c, 6.5f, 0.18f, -1.2f, true);
        }

        // =====================================================================
        //  Двухэтажный дом: лестница на второй этаж, спальня и кабинет наверху
        // =====================================================================
        private static void BuildTwoStory(Ctx c)
        {
            c.width = 11.6f; c.d = 9.0f; c.h = 6.0f;
            c.wall = c.M.Wall(4);
            c.trim = c.M.Colored(new Color(0.88f, 0.85f, 0.78f));
            c.roofMat = c.M.Roof;
            float w = c.width, d = c.d, top = FloorY + c.h, floorGap = 3.0f;
            Transform h = c.house;

            Foundation(c);

            Wall(c, h, true, d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-3.5f, 1.7f), DoorOpening(0f, 1.2f), Window(3.5f, 1.7f),
                        Window(-3.4f, 1.5f, 3.95f, 5.1f), Window(0f, 1.5f, 3.95f, 5.1f), Window(3.4f, 1.5f, 3.95f, 5.1f) });
            Wall(c, h, true, -d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-2.6f, 1.7f), Window(2.6f, 1.7f),
                        Window(-2.6f, 1.6f, 3.95f, 5.1f), Window(2.6f, 1.6f, 3.95f, 5.1f) });
            Wall(c, h, false, -w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(-2.9f, 1.3f), Window(-1.6f, 1.4f, 3.95f, 5.1f), Window(1.8f, 1.4f, 3.95f, 5.1f) });
            Wall(c, h, false, w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(2.2f, 1.4f), Window(-1.8f, 1.4f, 3.95f, 5.1f), Window(1.8f, 1.4f, 3.95f, 5.1f) }, 100f, false);

            // Перекрытие второго этажа с широким проёмом под лестницу у левой стены.
            // Лестница поднимается от задней стены к фасаду; перед первым шагом оставлена свободная площадка ~1,9 м.
            const int steps = 12;
            float rise = floorGap / steps;
            const float run = 0.32f;
            float stairW = 1.42f;
            float stairX = -w * 0.5f + 0.12f + 0.34f + stairW * 0.5f;
            float stairStart = -2.45f;
            float stairRun = steps * run;
            float holeX = -3.72f;
            float holeZStart = stairStart - 0.2f;
            float holeZEnd = stairStart + stairRun;
            float slabY = floorGap + FloorY - 0.09f;

            float rightW = w * 0.5f + 0.12f - holeX;
            c.w.Prim("Floor2Main", new Vector3((holeX + w * 0.5f + 0.12f) * 0.5f, slabY, 0f),
                new Vector3(rightW, 0.18f, d + 0.24f), c.M.Wood, h, true);
            float leftW = holeX + w * 0.5f + 0.12f;
            float leftX = holeX - leftW * 0.5f;
            float backLen = holeZStart + d * 0.5f + 0.12f;
            c.w.Prim("Floor2Back", new Vector3(leftX, slabY, (-d * 0.5f - 0.12f + holeZStart) * 0.5f),
                new Vector3(leftW, 0.18f, backLen), c.M.Wood, h, true);
            float frontLen = d * 0.5f + 0.12f - holeZEnd;
            c.w.Prim("Floor2Front", new Vector3(leftX, slabY, (holeZEnd + d * 0.5f + 0.12f) * 0.5f),
                new Vector3(leftW, 0.18f, frontLen), c.M.Wood, h, true);

            // Лестница: 12 ступеней по 25 см — комфортный подъём для CharacterController.
            Material darkWood = c.M.Colored(new Color(0.42f, 0.28f, 0.17f));
            for (int i = 0; i < steps; i++)
            {
                float stepTop = FloorY + (i + 1) * rise;
                float zc = stairStart + (i + 0.5f) * run;
                c.w.Prim("StairStep", new Vector3(stairX, (FloorY + stepTop) * 0.5f, zc),
                    new Vector3(stairW, stepTop - FloorY, run + 0.025f), i % 2 == 0 ? c.M.Wood : darkWood, h, true);
            }

            // Перила вдоль лестницы (справа): стойки на каждой второй ступени и наклонный поручень.
            float railX = stairX + stairW * 0.5f + 0.05f;
            for (int i = 0; i < steps; i += 2)
            {
                float z = stairStart + (i + 0.5f) * run;
                float baseY = FloorY + (i + 1) * rise;
                c.w.Prim("RailPost", new Vector3(railX, baseY + 0.46f, z), new Vector3(0.06f, 0.92f, 0.06f), c.trim, h, false);
            }
            float railDz = stairRun;
            float railDy = floorGap - rise;
            float railLen = Mathf.Sqrt(railDz * railDz + railDy * railDy);
            float railAngle = -Mathf.Atan2(railDy, railDz) * Mathf.Rad2Deg;
            float railY0 = FloorY + rise + 0.92f;
            c.w.PrimEuler("StairRail", new Vector3(railX, railY0 + railDy * 0.5f, stairStart + railDz * 0.5f),
                new Vector3(0.08f, 0.08f, railLen + 0.12f), new Vector3(railAngle, 0f, 0f), darkWood, h, false);

            // Ограждение проёма на втором этаже: невысокие деревянные панели с накладкой.
            float upperBase = floorGap + FloorY;
            float guardH = 0.9f;
            Material guardMat = c.M.Colored(new Color(0.48f, 0.34f, 0.21f));
            float sideZ0 = holeZStart + 0.03f;
            float sideZ1 = holeZEnd - 0.06f;
            c.w.Prim("StairwellGuardSide", new Vector3(holeX + 0.07f, upperBase + guardH * 0.5f, (sideZ0 + sideZ1) * 0.5f),
                new Vector3(0.13f, guardH, sideZ1 - sideZ0), guardMat, h, true);
            c.w.Prim("StairwellGuardSideCap", new Vector3(holeX + 0.07f, upperBase + guardH + 0.035f, (sideZ0 + sideZ1) * 0.5f),
                new Vector3(0.21f, 0.07f, sideZ1 - sideZ0 + 0.06f), c.trim, h, false);
            float backX0 = -w * 0.5f + 0.12f;
            float backX1 = holeX + 0.135f;
            c.w.Prim("StairwellGuardBack", new Vector3((backX0 + backX1) * 0.5f, upperBase + guardH * 0.5f, holeZStart + 0.07f),
                new Vector3(backX1 - backX0, guardH, 0.13f), guardMat, h, true);
            c.w.Prim("StairwellGuardBackCap", new Vector3((backX0 + backX1) * 0.5f, upperBase + guardH + 0.035f, holeZStart + 0.07f),
                new Vector3(backX1 - backX0 + 0.06f, 0.07f, 0.21f), c.trim, h, false);

            GableRoof(c, h, w, d, top, 2.4f, c.roofMat, true);
            Chimney(c, h, w * 0.22f, -d * 0.25f, top, 2.8f);
            Porch(c, h, d, 4.6f, 1.55f, 2.82f);

            ExteriorLamp(c, h, 1.05f, 2.48f, d * 0.5f + 0.18f, 0f);
            FlowerBox(c, h, 3.5f, 0.94f, d * 0.5f + 0.28f);
            FlowerBox(c, h, -3.5f, 0.94f, d * 0.5f + 0.28f);

            // Первый этаж: проход от входной двери до лестницы свободен, коврик у входа.
            c.w.Prim("Doormat", new Vector3(0f, FloorY + 0.03f, 3.65f), new Vector3(1.05f, 0.03f, 0.65f),
                c.M.Colored(new Color(0.3f, 0.22f, 0.16f)), h, false);
            HouseFurniture.Kitchen(c.w, h, 3.1f, -3.78f, 0f, 2.7f);
            HouseFurniture.Fridge(c.w, h, 5.1f, -3.85f, 0f);
            HouseFurniture.TV(c.w, h, 3.0f, 3.9f, 180f);
            HouseFurniture.Sofa(c.w, h, 3.0f, 1.45f, 0f);
            HouseFurniture.Rug(c.w, h, 3.0f, 2.7f, 0f, 2.9f, 1.9f);
            HouseFurniture.FloorLamp(c.w, h, 5.2f, 4.05f);
            HouseFurniture.Table(c.w, h, 0.9f, -2.55f, 0f, 1.6f, 0.95f);
            HouseFurniture.Chair(c.w, h, 0.9f, -1.9f, 180f);
            HouseFurniture.Chair(c.w, h, 0.9f, -3.2f, 0f);
            HouseFurniture.Plant(c.w, h, -1.05f, 3.95f);
            HouseFurniture.Crate(c.w, h, -4.9f, 3.6f, 12f, 0.72f);
            HouseFurniture.Painting(c.w, h, new Vector3(w * 0.5f - 0.18f, 2.2f, 3.15f), -90f, 0);
            HouseFurniture.AddLight(h, new Vector3(0.3f, 2.45f, 0.5f), new Color(1f, 0.86f, 0.68f), 1.35f, 9.5f);

            // Второй этаж: отдельная группа, поднятая на 3 м.
            var upper = new GameObject("UpperFloor").transform;
            upper.SetParent(h, false);
            upper.localPosition = new Vector3(0f, floorGap, 0f);

            HouseFurniture.Bed(c.w, upper, 2.5f, 2.9f, 0f);
            HouseFurniture.Wardrobe(c.w, upper, 5.12f, 0.9f, -90f);
            HouseFurniture.Bookshelf(c.w, upper, -0.9f, -4.02f, 0f);
            HouseFurniture.Table(c.w, upper, -2.85f, -1.2f, 90f, 1.5f, 0.85f);
            HouseFurniture.Chair(c.w, upper, -2.0f, -1.2f, -90f);
            HouseFurniture.Rug(c.w, upper, 0.4f, 1.2f, 0f, 2.4f, 1.6f);
            HouseFurniture.FloorLamp(c.w, upper, 4.95f, 3.8f);
            HouseFurniture.Crate(c.w, upper, 4.75f, -2.85f, 15f, 0.7f);
            HouseFurniture.Painting(c.w, upper, new Vector3(w * 0.5f - 0.18f, 1.9f, -1.6f), -90f, 1);
            HouseFurniture.AddLight(upper, new Vector3(0.3f, 2.35f, 0.3f), new Color(1f, 0.88f, 0.7f), 1.3f, 9f);

            float fy = floorGap;
            Spot(c, 0.9f, 0.95f, -2.55f);
            Spot(c, 3.1f, 1.08f, -3.78f);
            Spot(c, 3.0f, 0.74f, 3.9f);
            Spot(c, 3.0f, 0.78f, 1.45f);
            Spot(c, -4.9f, 0.18f, 3.6f, true);
            Spot(c, -2.85f, fy + 0.95f, -1.2f);
            Spot(c, 2.5f, fy + 0.75f, 2.9f);
            Spot(c, 4.75f, fy + 0.18f, -2.85f);
            Spot(c, 0.6f, fy + 0.18f, 1.2f, true);
            Spot(c, 4.8f, 0.18f, -0.3f, true);
        }

        // =====================================================================
        //  Кирпичный современный дом с плоской крышей и навесом на колоннах
        // =====================================================================
        private static void BuildBrickModern(Ctx c)
        {
            c.width = 12.6f; c.d = 10.0f; c.h = 3.2f;
            c.wall = c.M.Brick;
            c.trim = c.M.Colored(new Color(0.19f, 0.2f, 0.21f));
            c.roofMat = c.M.FactoryDark;
            float w = c.width, d = c.d, top = FloorY + c.h;
            Transform h = c.house;

            Foundation(c, 1);

            Wall(c, h, true, d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-3.7f, 3.0f, 0.95f, 2.35f), DoorOpening(0f, 1.25f), Window(3.7f, 3.0f, 0.95f, 2.35f) });
            Wall(c, h, true, -d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-4.3f, 1.7f, 1.0f, 2.3f), Window(0f, 3.2f, 0.55f, 2.35f), Window(4.3f, 1.7f, 1.0f, 2.3f) });
            Wall(c, h, false, -w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(0f, 2.6f, 1.0f, 2.3f) });
            Wall(c, h, false, w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(-1.8f, 2.2f, 1.0f, 2.3f), Window(2.4f, 1.2f, 1.0f, 2.3f) }, 100f, false);

            FlatRoof(c, h, w, d, top, c.roofMat);

            // Крыльцо-площадка и отдельный навес на тёмных колоннах.
            Porch(c, h, d, 5.0f, 1.8f, 0f, false, false, null, c.M.Concrete);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 2.15f;
                c.w.Prim("CanopyColumn", new Vector3(x, FloorY + 1.3f, d * 0.5f + 1.45f),
                    new Vector3(0.24f, 2.6f, 0.24f), c.M.DarkMetal, h, true);
            }
            c.w.Prim("CanopyRoof", new Vector3(0f, 2.86f, d * 0.5f + 0.86f), new Vector3(5.5f, 0.24f, 2.1f), c.M.FactoryDark, h, false);
            c.w.Prim("CanopyLightStrip", new Vector3(0f, 2.725f, d * 0.5f + 1.45f), new Vector3(3.8f, 0.035f, 0.09f), c.M.Lamp, h, false);
            c.w.Prim("CanopyLightStrip2", new Vector3(0f, 2.725f, d * 0.5f + 0.55f), new Vector3(3.8f, 0.035f, 0.09f), c.M.Lamp, h, false);
            ExteriorLamp(c, h, 1.0f, 2.5f, d * 0.5f + 0.18f, 0f);
            FlowerBox(c, h, 3.7f, 0.84f, d * 0.5f + 0.28f);
            FlowerBox(c, h, -3.7f, 0.84f, d * 0.5f + 0.28f);

            // Кухня вдоль правой стены, обеденная зона в центре.
            HouseFurniture.Kitchen(c.w, h, 5.55f, -1.8f, -90f, 3.0f);
            HouseFurniture.Fridge(c.w, h, 5.5f, -4.2f, -90f);
            HouseFurniture.Table(c.w, h, 2.6f, -2.5f, 0f, 1.9f, 1.0f);
            HouseFurniture.Chair(c.w, h, 2.6f, -1.72f, 180f);
            HouseFurniture.Chair(c.w, h, 1.38f, -2.5f, 90f);
            HouseFurniture.Chair(c.w, h, 3.82f, -2.5f, -90f);

            // Гостиная.
            HouseFurniture.Sofa(c.w, h, -3.2f, 2.1f, 0f);
            HouseFurniture.TV(c.w, h, -3.2f, 4.3f, 180f);
            HouseFurniture.Rug(c.w, h, -3.2f, 3.2f, 0f, 3.2f, 2.0f);
            HouseFurniture.FloorLamp(c.w, h, -5.7f, 4.2f);
            HouseFurniture.Plant(c.w, h, -1.05f, 4.2f);

            // Спальная зона в левом дальнем углу.
            HouseFurniture.Bed(c.w, h, -4.4f, -3.2f, 180f);
            HouseFurniture.Bookshelf(c.w, h, -5.95f, -0.9f, 90f);
            HouseFurniture.Crate(c.w, h, -2.0f, -4.35f, 5f, 0.7f);
            HouseFurniture.Painting(c.w, h, new Vector3(-w * 0.5f + 0.18f, 2.3f, 3.6f), 90f, 1);

            Spot(c, 2.6f, 0.95f, -2.5f);
            Spot(c, 5.47f, 1.08f, -1.8f);
            Spot(c, -3.2f, 0.74f, 4.3f);
            Spot(c, -3.2f, 0.78f, 2.1f);
            Spot(c, -4.4f, 0.75f, -3.2f);
            Spot(c, -2.0f, 0.18f, -4.35f, true);
            Spot(c, -5.5f, 0.18f, -1.6f, true);
            Spot(c, 0.2f, 0.18f, 3.7f, true);
        }

        // =====================================================================
        //  Длинный ранчо: широкий фасад, крыльцо во всю стену, низкая крыша
        // =====================================================================
        private static void BuildLongRanch(Ctx c)
        {
            c.width = 17.0f; c.d = 9.2f; c.h = 3.05f;
            c.wall = c.M.Wall(1);
            c.trim = c.M.Colored(new Color(0.93f, 0.9f, 0.82f));
            c.roofMat = c.M.Colored(new Color(0.27f, 0.19f, 0.16f));
            float w = c.width, d = c.d, top = FloorY + c.h;
            Transform h = c.house;
            Material shutter = c.M.Colored(new Color(0.36f, 0.22f, 0.17f));

            Foundation(c);

            Wall(c, h, true, d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-6.5f, 1.5f), Window(-4.0f, 1.8f), DoorOpening(0f, 1.2f), Window(4.0f, 1.8f), Window(6.5f, 1.5f) });
            Wall(c, h, true, -d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-5.6f, 1.7f), Window(-1.9f, 1.7f), Window(1.9f, 1.7f), Window(5.6f, 1.7f) });
            Wall(c, h, false, -w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(-2.0f, 1.5f), Window(2.0f, 1.5f) });
            Wall(c, h, false, w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(-2.2f, 1.5f), Window(2.2f, 1.5f) }, 100f, false);

            Shutters(c, h, d * 0.5f + 0.09f, 4.0f, 1.8f, shutter);
            Shutters(c, h, d * 0.5f + 0.09f, -4.0f, 1.8f, shutter);
            GableRoof(c, h, w, d, top, 1.9f, c.roofMat, true, 0.65f);
            Chimney(c, h, w * 0.3f, -d * 0.2f, top, 2.6f);
            Porch(c, h, d, w - 1.4f, 1.9f, 2.8f);

            ExteriorLamp(c, h, 1.15f, 2.48f, d * 0.5f + 0.18f, 0f);
            FlowerBox(c, h, -4.0f, 0.97f, d * 0.5f + 0.28f);
            FlowerBox(c, h, 4.0f, 0.97f, d * 0.5f + 0.28f);
            FlowerBox(c, h, -6.5f, 0.97f, d * 0.5f + 0.28f);
            FlowerBox(c, h, 6.5f, 0.97f, d * 0.5f + 0.28f);

            // Гостиная в центре-справа.
            HouseFurniture.TV(c.w, h, 2.6f, 4.0f, 180f);
            HouseFurniture.Sofa(c.w, h, 2.6f, 1.6f, 0f);
            HouseFurniture.Rug(c.w, h, 2.6f, 2.75f, 0f, 3.2f, 2.0f);
            HouseFurniture.FloorLamp(c.w, h, 5.0f, 3.9f, true);
            HouseFurniture.Bookshelf(c.w, h, 3.75f, -4.1f, 0f);

            // Кухня и стол слева.
            HouseFurniture.Kitchen(c.w, h, -6.1f, -3.85f, 0f, 3.2f);
            HouseFurniture.Fridge(c.w, h, -3.55f, -4.05f, 0f);
            HouseFurniture.Table(c.w, h, -1.2f, -2.6f, 0f, 2.0f, 1.0f);
            HouseFurniture.Chair(c.w, h, -1.2f, -1.82f, 180f);
            HouseFurniture.Chair(c.w, h, -1.2f, -3.38f, 0f);
            HouseFurniture.Chair(c.w, h, 0.15f, -2.6f, -90f);

            // Спальня справа сзади.
            HouseFurniture.Bed(c.w, h, 6.3f, -2.7f, 180f);
            HouseFurniture.Wardrobe(c.w, h, 8.0f, -0.2f, -90f);
            HouseFurniture.FloorLamp(c.w, h, 7.65f, 3.85f, false);
            HouseFurniture.Plant(c.w, h, 1.25f, 4.0f);
            HouseFurniture.Crate(c.w, h, -7.85f, 3.5f, 10f, 0.7f);
            HouseFurniture.Crate(c.w, h, 4.75f, -0.15f, 18f, 0.68f);
            HouseFurniture.Painting(c.w, h, new Vector3(w * 0.5f - 0.18f, 2.1f, 2.4f), -90f, 2);
            HouseFurniture.Painting(c.w, h, new Vector3(-w * 0.5f + 0.18f, 2.1f, 3.8f), 90f, 0);

            Spot(c, -1.2f, 0.95f, -2.6f);
            Spot(c, -6.1f, 1.08f, -3.85f);
            Spot(c, 2.6f, 0.74f, 4.0f);
            Spot(c, 2.6f, 0.78f, 1.6f);
            Spot(c, 6.3f, 0.75f, -2.7f);
            Spot(c, -7.55f, 0.18f, 3.45f, true);
            Spot(c, 4.75f, 0.18f, 0.45f, true);
            Spot(c, 1.3f, 0.18f, 3.6f, true);
            Spot(c, 7.6f, 0.18f, 1.6f, true);
        }

        // =====================================================================
        //  Лесная избушка: бревенчатые стены, крутая крыша, очаг и двухъярусная кровать
        // =====================================================================
        private static void BuildCabin(Ctx c)
        {
            c.width = 8.4f; c.d = 7.0f; c.h = 3.0f;
            c.wall = c.M.Colored(new Color(0.4f, 0.27f, 0.17f));
            c.trim = c.M.Colored(new Color(0.27f, 0.18f, 0.11f));
            c.roofMat = c.M.Colored(new Color(0.22f, 0.17f, 0.15f));
            float w = c.width, d = c.d, top = FloorY + c.h;
            Transform h = c.house;

            Foundation(c);

            Wall(c, h, true, d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(-2.5f, 1.25f, 1.1f, 2.2f), DoorOpening(0f, 1.1f) });
            Wall(c, h, true, -d * 0.5f, -w * 0.5f, w * 0.5f, FloorY, top, c.wall,
                new[] { Window(0f, 1.4f, 1.15f, 2.2f) });
            Wall(c, h, false, -w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(1.6f, 1.0f, 1.15f, 2.2f) });
            Wall(c, h, false, w * 0.5f, -d * 0.5f, d * 0.5f, FloorY, top, c.wall,
                new[] { Window(1.9f, 0.9f, 1.2f, 2.2f) }, 100f, false);

            GableRoof(c, h, w, d, top, 2.6f, c.roofMat, true, 0.55f);
            Porch(c, h, d, 3.2f, 1.45f, 2.72f, true, true, c.M.TreeTrunk, c.M.Wood);

            // Наружный каменный дымоход.
            c.w.Prim("StoneChimney", new Vector3(w * 0.5f + 0.55f, 2.9f, -1.4f), new Vector3(0.9f, 5.8f, 1.0f), c.M.Concrete, h, true);
            c.w.Prim("ChimneyCap", new Vector3(w * 0.5f + 0.55f, 5.86f, -1.4f), new Vector3(1.1f, 0.16f, 1.2f), c.M.DarkMetal, h, false);
            c.w.Prim("ChimneyBase", new Vector3(w * 0.5f + 0.55f, 0.35f, -1.4f), new Vector3(1.1f, 0.7f, 1.2f), c.M.Concrete, h, true);

            HouseFurniture.Fireplace(c.w, h, 3.62f, -1.4f, -90f);
            HouseFurniture.BunkBed(c.w, h, -3.0f, -2.2f, 0f);
            HouseFurniture.Table(c.w, h, 0.5f, -1.5f, 0f, 1.4f, 0.85f);
            HouseFurniture.Chair(c.w, h, 1.7f, -1.5f, -90f);
            HouseFurniture.Rug(c.w, h, 0.0f, 0.9f, 0f, 2.3f, 1.5f);
            HouseFurniture.Crate(c.w, h, -3.1f, 2.55f, 8f, 0.75f);
            HouseFurniture.Crate(c.w, h, -2.25f, 2.7f, -12f, 0.62f);
            HouseFurniture.Barrel(c.w, h, 3.5f, 2.6f, true);
            HouseFurniture.FloorLamp(c.w, h, -3.45f, 0.6f, false);
            HouseFurniture.AddLight(h, new Vector3(-0.2f, 2.5f, 0.2f), new Color(1f, 0.72f, 0.42f), 1.45f, 8f);
            HouseFurniture.Painting(c.w, h, new Vector3(0.9f, 2.15f, -d * 0.5f + 0.15f), 0f, 2);

            Spot(c, 0.5f, 0.95f, -1.5f);
            Spot(c, -3.0f, 0.76f, -2.2f);
            Spot(c, -3.1f, 0.18f, 2.55f);
            Spot(c, -2.25f, 0.18f, 2.7f, true);
            Spot(c, 2.5f, 0.18f, 2.4f, true);
            Spot(c, 0.0f, 0.18f, 1.4f, true);
        }

        // =====================================================================
        //  Общие детали фасада
        // =====================================================================

        private static void Shutters(Ctx c, Transform parent, float z, float centerX, float windowWidth, Material mat)
        {
            float offset = windowWidth * 0.5f + 0.2f;
            for (int side = -1; side <= 1; side += 2)
            {
                float x = centerX + side * offset;
                c.w.Prim("Shutter", new Vector3(x, (WindowSill + WindowTop) * 0.5f, z),
                    new Vector3(0.3f, WindowTop - WindowSill + 0.08f, 0.07f), mat, parent, false);
                for (int slat = 0; slat < 5; slat++)
                {
                    c.w.Prim("ShutterSlat", new Vector3(x, WindowSill + 0.15f + slat * 0.22f, z + 0.04f),
                        new Vector3(0.22f, 0.04f, 0.03f), c.trim, parent, false);
                }
            }
        }

        private static void Chimney(Ctx c, Transform parent, float x, float z, float roofBase, float height)
        {
            c.w.Prim("Chimney", new Vector3(x, roofBase + height * 0.46f, z), new Vector3(0.82f, height, 0.82f), c.M.Brick, parent, false);
            c.w.Prim("ChimneyCap", new Vector3(x, roofBase + height * 1.02f, z), new Vector3(1.02f, 0.14f, 1.02f), c.M.Concrete, parent, false);
            c.w.Prim("ChimneyPot", new Vector3(x, roofBase + height * 1.12f, z), new Vector3(0.44f, 0.22f, 0.44f), c.M.DarkMetal, parent, false);
        }
    }
}
