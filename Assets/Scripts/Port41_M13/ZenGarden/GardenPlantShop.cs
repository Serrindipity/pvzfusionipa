using System.Collections.Generic;
using Port41.M11a;
using UnityEngine;
using UnityEngine.Events;
using PlantType = MixData.PlantType;

namespace ZenGarden
{
    /// <summary>
    /// The plant shop: the garden's pots fill with plants for sale, and the wheelbarrow buys one.
    /// </summary>
    public partial class GardenUI
    {
        private const int PlantPrice = 10000;

        /// <summary>Sold besides the basic plants; the original's list.</summary>
        private static readonly int[] ExtraShopPlants =
        {
            5004, 309, 218, 986, 223, 1342, 1239, 1242, 1234, 1135, 1285, 1139, 1146, 1142,
            1144, 1070, 1060, 1027, 1020, 1029, 1159, 1160, 1028, 1096, 1097, 1099, 1095, 976,
            1098, 1094, 1109, 1129, 1151, 245, 248, 254, 253, 249, 244, 1168, 242, 243,
            33, 926, 241, 1188, 34, 35, 300, 240, 1210, 1214, 1208, 1211, 1215, 235,
            236, 237, 238, 1225, 1224, 1223, 1480, 1481, 1483, 1482, 1226, 1265, 234, 1120,
            1247, 1161, 1174, 1132, 252, 1067, 1169, 1253, 1252, 1266, 1300, 1316, 1315, 301,
            302, 229, 1306, 230, 231, 232, 303, 304, 305, 227, 1368, 220, 306, 307,
            222, 308, 310, 1443, 1444, 5003, 1450, 311, 1473, 1487, 1503, 312, 313, 1491,
            1490, 210
        };

        public void EnterStore()
        {
            if (inStore) return;
            if (plantOnWheel != null)
            {
                Tell("请先将手推车中的植物放下", 10f);
                return;
            }
            CancelCarriedPlant();
            inStore = true;
            Tell("使用手推车购买植物", 3f);
            ShowStoreControls(true);
            if (currentPageText != null) currentPageText.text = "商店";
            StockShop();
            GameAPP.PlaySound(19);
        }

        public void RefreshStore()
        {
            if (inStore) StockShop();
        }

        public void ExitStore()
        {
            if (!inStore) return;
            CancelCarriedPlant();
            inStore = false;
            ShowStoreControls(false);
            EnterPage(currentPage);
        }

        private void ShowStoreControls(bool shopping)
        {
            if (storeButton != null) storeButton.SetActive(!shopping);
            if (exitStoreButton != null) exitStoreButton.SetActive(shopping);
            if (refreshStoreButton != null) refreshStoreButton.SetActive(shopping);
        }

        private void StockShop()
        {
            var pool = ShopPool();
            if (session == null || pool.Count == 0) return;
            var stock = new List<GardenPlantData>();
            for (int row = 0; row < GardenData.PageRow; row++)
                for (int column = 0; column < GardenData.PageColumn; column++)
                    stock.Add(new GardenPlantData(column, row, pool[Random.Range(0, pool.Count)], -1));
            session.ShowShopStock(stock);
        }

        private static List<PlantType> ShopPool()
        {
            var ids = new HashSet<int>(Port41CatalogIds.BasicPlantIds);
            ids.UnionWith(ExtraShopPlants);
            var pool = new List<PlantType>();
            foreach (int id in ids)
                if (GameAPP.plantPrefab[id] != null && !TypeMgr.IsPot((PlantType)id))
                    pool.Add((PlantType)id);
            return pool;
        }

        internal void ConfirmPurchase(GardenPlant offer)
        {
            if (offer == null || offer.data == null) return;
            var prefab = Resources.Load<GameObject>("ui/prefabs/ConfirmMenu");
            if (!(PushPrefab(prefab) is ConfirmMenu menu) || menu.activeButton == null) return;
            menu.SetTitle($"购买植物需要花费{PlantPrice}");
            menu.activeButton.clickEvent ??= new UnityEvent();
            menu.activeButton.clickEvent.AddListener(() =>
            {
                Buy(offer);
                menu.PopMenu();
            });
        }

        private void Buy(GardenPlant offer)
        {
            if (offer == null || offer.data == null || !gardenPlants.Contains(offer) || Data == null) return;
            if (EvolutionEconomy.GetMoney() < PlantPrice)
            {
                Tell("余额不足", 3f);
                return;
            }
            if (!Data.TryAddPlantData(out var bought, offer.data.thePlantType, currentPage))
            {
                Tell("购买失败，花园已满", 3f);
                return;
            }
            EvolutionEconomy.TrySpendMoney(PlantPrice);
            Data.Save("buy");
            offer.Die();
            Tell($"购买成功，植物已放在第{bought.page + 1}页的第{bought.thePlantRow + 1}行{bought.thePlantColumn + 1}列格子中", 5f);
        }

        private static void Tell(string message, float seconds) => InGameText.Instance?.ShowText(message, seconds, -400f);
    }
}
