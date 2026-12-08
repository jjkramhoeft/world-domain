namespace model;

/// <summary>
/// A crop: a variant of a resource that is sown or planted, with the growing conditions it needs
/// (map-generation.md Appendix B). 108 crops over seven resources, declared in the listed order,
/// grain first and dyes last. The order gives the crop number, which is part of the hash purpose
/// of the county gate, so a new crop goes last. The numbers are transcribed from Appendix B row by
/// row: temperature in °C, water in mm, farmland flat / lowland / hills / mountains.
/// </summary>
public sealed class Crop : StaticType<Crop>
{
    // Grain
    public static readonly Crop BreadWheat = new("breadWheat", "bread wheat", Resource.Grain, new(5, 15, 23, 27), new(300, 750, 900, 1600), new(1, 1, 0.6, 0.3));

    public static readonly Crop DurumWheat = new("durumWheat", "durum wheat", Resource.Grain, new(6, 17, 25, 30), new(400, 500, 700, 800), new(1, 1, 0.6, 0.3), minT: 9);

    public static readonly Crop Barley = new("barley", "barley", Resource.Grain, new(2, 15, 20, 40), new(200, 500, 1000, 2000), new(1, 1, 0.6, 0.3), k: 0.85);

    public static readonly Crop Rye = new("rye", "rye", Resource.Grain, new(3, 15, 20, 31), new(400, 600, 1000, 2000), new(1, 1, 0.6, 0.3), maxT: 12, k: 0.8);

    public static readonly Crop Oats = new("oats", "oats", Resource.Grain, new(5, 16, 20, 30), new(250, 600, 1000, 1500), new(1, 1, 0.6, 0.3), maxT: 13, k: 0.8);

    public static readonly Crop PaddyRice = new("paddyRice", "paddy rice", Resource.Grain, new(10, 20, 30, 36), new(1000, 1500, 2000, 4000), new(1, 1, 0.35, 0), minT: 12);

    public static readonly Crop Maize = new("maize", "maize", Resource.Grain, new(10, 18, 33, 47), new(400, 600, 1200, 1800), new(1, 1, 0.6, 0.3), minT: 9);

    public static readonly Crop Sorghum = new("sorghum", "sorghum", Resource.Grain, new(8, 22, 35, 40), new(300, 400, 600, 700), new(1, 1, 0.6, 0.3), minT: 16, k: 0.6);

    public static readonly Crop PearlMillet = new("pearlMillet", "pearl millet", Resource.Grain, new(12, 25, 35, 40), new(200, 400, 900, 1700), new(1, 1, 0.6, 0.3), minT: 18, k: 0.5);

    public static readonly Crop FingerMillet = new("fingerMillet", "finger millet", Resource.Grain, new(8, 18, 30, 35), new(300, 500, 1100, 4300), new(0.4, 0.6, 1, 0.9), minT: 14, k: 0.6);

    public static readonly Crop ProsoMillet = new("prosoMillet", "proso millet", Resource.Grain, new(15, 20, 32, 45), new(200, 500, 750, 1000), new(1, 1, 0.6, 0.3), maxT: 16, k: 0.6);

    public static readonly Crop Buckwheat = new("buckwheat", "buckwheat", Resource.Grain, new(7, 17, 27, 40), new(400, 700, 1000, 1300), new(0.6, 0.85, 1, 0.6), maxT: 12, k: 0.6);

    public static readonly Crop Fonio = new("fonio", "fonio", Resource.Grain, new(18, 22, 27, 31), new(400, 900, 1600, 2800), new(1, 1, 0.6, 0.3), minT: 20, k: 0.4);

    public static readonly Crop Teff = new("teff", "teff", Resource.Grain, new(2, 22, 28, 30), new(300, 600, 1200, 2500), new(0.4, 0.6, 1, 0.9), needs: CropNeed.Highland, k: 0.6);

    public static readonly Crop Quinoa = new("quinoa", "quinoa", Resource.Grain, new(2, 14, 18, 35), new(250, 500, 1000, 2600), new(0.4, 0.6, 1, 0.9), needs: CropNeed.Highland, k: 0.6);

    // Produce
    public static readonly Crop Potato = new("potato", "potato", Resource.Produce, new(7, 15, 25, 30), new(250, 500, 800, 2000), new(0.8, 1, 1, 0.7), maxT: 17);

    public static readonly Crop Cassava = new("cassava", "cassava", Resource.Produce, new(10, 20, 29, 35), new(500, 1000, 1500, 5000), new(1, 1, 0.6, 0.3), minT: 18);

    public static readonly Crop SweetPotato = new("sweetPotato", "sweet potato", Resource.Produce, new(10, 18, 28, 38), new(350, 750, 2000, 5000), new(1, 1, 0.6, 0.3), minT: 15);

    public static readonly Crop GreaterYam = new("greaterYam", "greater yam", Resource.Produce, new(14, 20, 32, 40), new(700, 1200, 4000, 8000), new(1, 1, 0.6, 0.3), minT: 20);

    public static readonly Crop Taro = new("taro", "taro", Resource.Produce, new(10, 21, 28, 35), new(1000, 1800, 2700, 4100), new(1, 1, 0.35, 0), minT: 19);

    public static readonly Crop BananaAndPlantain = new("bananaAndPlantain", "banana and plantain", Resource.Produce, new(12, 23, 33, 42), new(650, 1200, 3600, 5000), new(1, 1, 0.6, 0.3), minT: 20, tree: true, k: 0.6);

    public static readonly Crop SagoPalm = new("sagoPalm", "sago palm", Resource.Produce, new(18, 25, 36, 40), new(2100, 3000, 4500, 5800), new(1, 1, 0, 0), minT: 23, tree: true, k: 0.6);

    public static readonly Crop FabaBean = new("fabaBean", "faba bean", Resource.Produce, new(5, 18, 28, 32), new(250, 650, 1000, 2600), new(1, 1, 0.6, 0.3), maxT: 16);

    public static readonly Crop Pea = new("pea", "pea", Resource.Produce, new(4, 10, 24, 30), new(350, 800, 1200, 2500), new(1, 1, 0.6, 0.3), maxT: 14);

    public static readonly Crop Lentil = new("lentil", "lentil", Resource.Produce, new(5, 15, 29, 32), new(250, 600, 1000, 2500), new(1, 1, 0.6, 0.3), minT: 8, maxT: 19);

    public static readonly Crop Chickpea = new("chickpea", "chickpea", Resource.Produce, new(7, 15, 29, 35), new(300, 600, 1000, 1800), new(1, 1, 0.6, 0.3), minT: 10);

    public static readonly Crop CommonBean = new("commonBean", "common bean", Resource.Produce, new(7, 16, 25, 32), new(300, 500, 2000, 4300), new(1, 1, 0.6, 0.3), minT: 10);

    public static readonly Crop Cowpea = new("cowpea", "cowpea", Resource.Produce, new(15, 25, 35, 40), new(300, 500, 1500, 4100), new(1, 1, 0.6, 0.3), minT: 19);

    public static readonly Crop CabbageAndKale = new("cabbageAndKale", "cabbage and kale", Resource.Produce, new(5, 10, 25, 30), new(450, 600, 1100, 1900), new(1, 1, 0.6, 0.3), maxT: 15);

    public static readonly Crop OnionAndAlliums = new("onionAndAlliums", "onion and alliums", Resource.Produce, new(4, 12, 25, 30), new(300, 350, 600, 2800), new(1, 1, 0.6, 0.3), k: 0.8);

    public static readonly Crop CarrotAndRootVegetables = new("carrotAndRootVegetables", "carrot and root vegetables", Resource.Produce, new(3, 15, 24, 30), new(400, 600, 1200, 4000), new(1, 1, 0.6, 0.3), maxT: 16);

    public static readonly Crop Melons = new("melons", "melons", Resource.Produce, new(15, 20, 35, 40), new(400, 500, 700, 1800), new(1, 1, 0.6, 0.3), minT: 14, k: 0.8);

    public static readonly Crop Enset = new("enset", "enset", Resource.Produce, new(8, 16, 24, 30), new(900, 1100, 1500, 1700), new(0.4, 0.6, 1, 0.9), tree: true, needs: CropNeed.Highland);

    // Orchard
    public static readonly Crop Olive = new("olive", "olive", Resource.Orchard, new(5, 20, 34, 40), new(200, 400, 700, 1200), new(0.6, 0.85, 1, 0.6), minT: 12, maxT: 21, tree: true);

    public static readonly Crop Grape = new("grape", "grape", Resource.Orchard, new(10, 18, 30, 38), new(400, 700, 850, 1200), new(0.6, 0.85, 1, 0.6), minT: 9, maxT: 20, tree: true);

    public static readonly Crop DatePalm = new("datePalm", "date palm", Resource.Orchard, new(10, 26, 45, 52), new(100, 200, 300, 400), new(1, 1, 0.35, 0), minT: 19, tree: true, needs: CropNeed.River);

    public static readonly Crop Fig = new("fig", "fig", Resource.Orchard, new(4, 16, 26, 38), new(300, 700, 1500, 2700), new(1, 1, 0.6, 0.3), minT: 11, tree: true, k: 0.8);

    public static readonly Crop Pomegranate = new("pomegranate", "pomegranate", Resource.Orchard, new(8, 23, 32, 40), new(400, 900, 1200, 4200), new(1, 1, 0.6, 0.3), minT: 13, tree: true, k: 0.8);

    public static readonly Crop Almond = new("almond", "almond", Resource.Orchard, new(10, 12, 35, 40), new(250, 600, 900, 1500), new(0.6, 0.85, 1, 0.6), minT: 11, maxT: 21, tree: true, k: 0.8);

    public static readonly Crop Pistachio = new("pistachio", "pistachio", Resource.Orchard, new(12, 25, 35, 40), new(250, 400, 700, 1100), new(0.6, 0.85, 1, 0.6), minT: 13, maxT: 22, tree: true, k: 0.7);

    public static readonly Crop Apple = new("apple", "apple", Resource.Orchard, new(8, 14, 27, 33), new(500, 700, 2500, 3200), new(0.6, 0.85, 1, 0.6), minT: 5, maxT: 15, tree: true);

    public static readonly Crop Pear = new("pear", "pear", Resource.Orchard, new(10, 20, 35, 37), new(400, 600, 900, 2100), new(0.6, 0.85, 1, 0.6), minT: 6, maxT: 16, tree: true, k: 0.8);

    public static readonly Crop PeachAndStoneFruit = new("peachAndStoneFruit", "peach and stone fruit", Resource.Orchard, new(7, 20, 33, 35), new(750, 900, 1100, 1600), new(1, 1, 0.6, 0.3), minT: 10, maxT: 19, tree: true, k: 0.9);

    public static readonly Crop Citrus = new("citrus", "citrus", Resource.Orchard, new(13, 20, 30, 38), new(450, 1200, 2000, 2700), new(1, 1, 0.6, 0.3), minT: 16, tree: true);

    public static readonly Crop Walnut = new("walnut", "walnut", Resource.Orchard, new(7, 15, 30, 40), new(400, 800, 1700, 2200), new(0.6, 0.85, 1, 0.6), minT: 7, maxT: 17, tree: true, k: 0.8);

    public static readonly Crop SweetChestnut = new("sweetChestnut", "sweet chestnut", Resource.Orchard, new(7, 15, 25, 30), new(500, 900, 1300, 1600), new(0.6, 0.85, 1, 0.6), minT: 8, maxT: 16, tree: true, k: 0.8);

    public static readonly Crop Hazel = new("hazel", "hazel", Resource.Orchard, new(5, 10, 24, 35), new(600, 900, 1100, 1400), new(1, 1, 0.6, 0.3), minT: 4, maxT: 14, tree: true, k: 0.6);

    public static readonly Crop Coconut = new("coconut", "coconut", Resource.Orchard, new(14, 22, 34, 38), new(650, 1200, 2400, 4000), new(1, 1, 0.6, 0.3), minT: 22, tree: true, needs: CropNeed.Coast);

    public static readonly Crop OilPalm = new("oilPalm", "oil palm", Resource.Orchard, new(12, 20, 35, 38), new(1000, 1500, 3000, 8000), new(1, 1, 0.35, 0), minT: 23, tree: true);

    public static readonly Crop Mango = new("mango", "mango", Resource.Orchard, new(8, 24, 30, 48), new(300, 600, 1500, 2600), new(1, 1, 0.6, 0.3), minT: 20, tree: true, k: 0.8);

    public static readonly Crop Cashew = new("cashew", "cashew", Resource.Orchard, new(5, 15, 35, 46), new(400, 750, 1600, 4000), new(1, 1, 0.6, 0.3), minT: 21, tree: true, k: 0.7);

    public static readonly Crop Shea = new("shea", "shea", Resource.Orchard, new(18, 24, 38, 43), new(300, 500, 1000, 1800), new(1, 1, 0.6, 0.3), minT: 23, tree: true, k: 0.7);

    public static readonly Crop Baobab = new("baobab", "baobab", Resource.Orchard, new(14, 26, 36, 42), new(250, 600, 1500, 4200), new(1, 1, 0.6, 0.3), minT: 23, tree: true, k: 0.5);

    public static readonly Crop Tamarind = new("tamarind", "tamarind", Resource.Orchard, new(12, 20, 35, 45), new(300, 800, 3000, 4500), new(1, 1, 0.6, 0.3), minT: 21, tree: true, k: 0.6);

    public static readonly Crop Breadfruit = new("breadfruit", "breadfruit", Resource.Orchard, new(16, 21, 33, 40), new(1000, 1500, 3000, 3500), new(1, 1, 0.6, 0.3), minT: 23, tree: true, k: 0.8);

    public static readonly Crop BrazilNut = new("brazilNut", "Brazil nut", Resource.Orchard, new(12, 20, 36, 40), new(1400, 2400, 2800, 3500), new(1, 1, 0.35, 0), minT: 23, tree: true, k: 0.7);

    public static readonly Crop Avocado = new("avocado", "avocado", Resource.Orchard, new(10, 14, 40, 45), new(300, 500, 2000, 2500), new(0.4, 0.6, 1, 0.9), tree: true, needs: CropNeed.Highland, k: 0.8);

    public static readonly Crop Sunflower = new("sunflower", "sunflower", Resource.Orchard, new(5, 17, 34, 45), new(300, 600, 1000, 1600), new(1, 1, 0.6, 0.3), minT: 6, maxT: 17, k: 0.6);

    public static readonly Crop Rapeseed = new("rapeseed", "rapeseed", Resource.Orchard, new(5, 15, 25, 41), new(400, 500, 1000, 2800), new(1, 1, 0.6, 0.3), maxT: 13, k: 0.6);

    public static readonly Crop Sesame = new("sesame", "sesame", Resource.Orchard, new(10, 20, 30, 40), new(300, 500, 1000, 1500), new(1, 1, 0.6, 0.3), minT: 17, k: 0.6);

    public static readonly Crop Groundnut = new("groundnut", "groundnut", Resource.Orchard, new(10, 22, 32, 45), new(400, 600, 1500, 4000), new(1, 1, 0.6, 0.3), minT: 18, k: 0.6);

    public static readonly Crop Soybean = new("soybean", "soybean", Resource.Orchard, new(10, 20, 33, 38), new(450, 600, 1500, 1800), new(1, 1, 0.6, 0.3), minT: 10, maxT: 19, k: 0.6);

    // Fibre
    public static readonly Crop Flax = new("flax", "flax", Resource.Fibre, new(5, 16, 24, 30), new(250, 500, 800, 1300), new(1, 1, 0.6, 0.3), maxT: 13);

    public static readonly Crop Hemp = new("hemp", "hemp", Resource.Fibre, new(6, 15, 28, 32), new(350, 600, 1200, 4000), new(1, 1, 0.6, 0.3), minT: 5, maxT: 17);

    public static readonly Crop Cotton = new("cotton", "cotton", Resource.Fibre, new(15, 22, 36, 42), new(450, 750, 1200, 1500), new(1, 1, 0.6, 0.3), minT: 17);

    public static readonly Crop Jute = new("jute", "jute", Resource.Fibre, new(13, 20, 37, 45), new(900, 1500, 3000, 3600), new(1, 1, 0.35, 0), minT: 21, needs: CropNeed.River);

    public static readonly Crop Ramie = new("ramie", "ramie", Resource.Fibre, new(10, 17, 27, 34), new(1000, 1500, 2500, 4000), new(1, 1, 0.6, 0.3), minT: 14, k: 0.8);

    public static readonly Crop Kenaf = new("kenaf", "kenaf", Resource.Fibre, new(10, 15, 28, 35), new(450, 600, 2000, 3000), new(1, 1, 0.6, 0.3), minT: 21, k: 0.7);

    public static readonly Crop SisalAndAgave = new("sisalAndAgave", "sisal and agave", Resource.Fibre, new(10, 15, 27, 45), new(500, 900, 1250, 1800), new(0.6, 0.85, 1, 0.6), minT: 18, tree: true, k: 0.7);

    public static readonly Crop Abaca = new("abaca", "abaca", Resource.Fibre, new(16, 20, 29, 33), new(700, 1800, 3000, 4400), new(1, 1, 0.6, 0.3), minT: 23, tree: true, k: 0.7);

    public static readonly Crop EspartoGrass = new("espartoGrass", "esparto grass", Resource.Fibre, new(3, 15, 25, 35), new(100, 200, 500, 600), new(0.6, 0.85, 1, 0.6), minT: 10, tree: true, k: 0.5);

    public static readonly Crop Silk = new("silk", "silk", Resource.Fibre, new(13, 20, 28, 45), new(300, 700, 2500, 5100), new(0.6, 0.85, 1, 0.6), minT: 12, maxT: 20, tree: true, gate: 0.2);

    public static readonly Crop Kapok = new("kapok", "kapok", Resource.Fibre, new(12, 17, 38, 40), new(750, 1500, 2500, 3000), new(1, 1, 0.6, 0.3), minT: 22, tree: true, k: 0.5);

    public static readonly Crop NewZealandFlax = new("newZealandFlax", "New Zealand flax", Resource.Fibre, new(9, 13, 25, 30), new(1300, 2000, 3000, 3800), new(1, 1, 0.6, 0.3), minT: 8, maxT: 15, tree: true, k: 0.6);

    public static readonly Crop NettleAndLimeBast = new("nettleAndLimeBast", "nettle and lime-bast", Resource.Fibre, new(5, 12, 22, 28), new(400, 500, 700, 800), new(1, 1, 0.6, 0.3), maxT: 12, tree: true, k: 0.35);

    // Spices & incense
    public static readonly Crop BlackPepper = new("blackPepper", "black pepper", Resource.Spices, new(10, 22, 35, 40), new(2000, 2500, 4000, 5500), new(1, 1, 0.6, 0.3), minT: 22, tree: true, gate: 0.08);

    public static readonly Crop Clove = new("clove", "clove", Resource.Spices, new(20, 24, 34, 38), new(1200, 1500, 3600, 4000), new(1, 1, 0.35, 0), minT: 24, tree: true, needs: CropNeed.Coast, gate: 0.06);

    public static readonly Crop NutmegAndMace = new("nutmegAndMace", "nutmeg and mace", Resource.Spices, new(12, 22, 34, 38), new(1200, 1500, 3500, 4000), new(1, 1, 0.35, 0), minT: 24, tree: true, needs: CropNeed.Coast, gate: 0.06);

    public static readonly Crop Cinnamon = new("cinnamon", "cinnamon", Resource.Spices, new(18, 24, 30, 36), new(1200, 2000, 2600, 3000), new(1, 1, 0.6, 0.3), minT: 22, tree: true, gate: 0.08);

    public static readonly Crop Cardamom = new("cardamom", "cardamom", Resource.Spices, new(10, 22, 30, 35), new(1500, 3000, 6000, 7000), new(0.4, 0.6, 1, 0.9), minT: 20, tree: true, gate: 0.1);

    public static readonly Crop Ginger = new("ginger", "ginger", Resource.Spices, new(13, 19, 29, 35), new(700, 1400, 3000, 4000), new(1, 1, 0.6, 0.3), minT: 20, gate: 0.1, k: 0.8);

    public static readonly Crop Turmeric = new("turmeric", "turmeric", Resource.Spices, new(18, 20, 28, 32), new(800, 1000, 2000, 3000), new(1, 1, 0.6, 0.3), minT: 20, gate: 0.1, k: 0.8);

    public static readonly Crop Vanilla = new("vanilla", "vanilla", Resource.Spices, new(10, 21, 30, 33), new(1500, 2000, 2500, 3000), new(1, 1, 0.35, 0), minT: 22, tree: true, gate: 0.05);

    public static readonly Crop ChiliPepper = new("chiliPepper", "chili pepper", Resource.Spices, new(8, 17, 30, 35), new(500, 600, 1250, 1700), new(1, 1, 0.6, 0.3), minT: 20, gate: 0.1, k: 0.7);

    public static readonly Crop Myrrh = new("myrrh", "myrrh", Resource.Spices, new(18, 23, 33, 40), new(250, 400, 800, 1000), new(0.6, 0.85, 1, 0.6), minT: 22, tree: true, gate: 0.1);

    public static readonly Crop Frankincense = new("frankincense", "frankincense", Resource.Spices, new(18, 26, 40, 47), new(100, 150, 400, 600), new(0, 0.5, 1, 1), minT: 22, tree: true, gate: 0.1);

    public static readonly Crop GumArabic = new("gumArabic", "gum arabic", Resource.Spices, new(14, 24, 32, 48), new(200, 300, 800, 2300), new(1, 1, 0.6, 0.3), minT: 21, tree: true, gate: 0.12, k: 0.7);

    public static readonly Crop Sandalwood = new("sandalwood", "sandalwood", Resource.Spices, new(10, 22, 30, 38), new(450, 800, 1400, 3000), new(0.6, 0.85, 1, 0.6), minT: 21, tree: true, gate: 0.07);

    public static readonly Crop RubberLatex = new("rubberLatex", "rubber latex", Resource.Spices, new(10, 24, 33, 45), new(1200, 2000, 4000, 6000), new(1, 1, 0.35, 0), minT: 23, tree: true, gate: 0.07, k: 0.7);

    // Stimulants & sugar
    public static readonly Crop SugarCane = new("sugarCane", "sugar cane", Resource.StimulantsAndSugar, new(15, 24, 37, 41), new(1000, 1500, 2000, 5000), new(1, 1, 0.35, 0), minT: 20, gate: 0.2);

    public static readonly Crop PalmSugarAndToddy = new("palmSugarAndToddy", "palm sugar and toddy", Resource.StimulantsAndSugar, new(16, 24, 32, 36), new(700, 1000, 1500, 4200), new(1, 1, 0.6, 0.3), minT: 22, tree: true, gate: 0.12, k: 0.5);

    public static readonly Crop Tea = new("tea", "tea", Resource.StimulantsAndSugar, new(8, 20, 30, 35), new(1000, 1400, 2000, 5000), new(0, 0.4, 1, 1), minT: 12, tree: true, gate: 0.15);

    public static readonly Crop Coffee = new("coffee", "coffee", Resource.StimulantsAndSugar, new(10, 14, 28, 34), new(750, 1400, 2300, 4200), new(0, 0.4, 1, 1), tree: true, needs: CropNeed.Highland, gate: 0.3);

    public static readonly Crop Cacao = new("cacao", "cacao", Resource.StimulantsAndSugar, new(10, 21, 32, 38), new(900, 1200, 3000, 7600), new(1, 1, 0.35, 0), minT: 22, tree: true, gate: 0.12);

    public static readonly Crop KolaNut = new("kolaNut", "kola nut", Resource.StimulantsAndSugar, new(10, 21, 30, 35), new(1200, 1400, 2500, 3500), new(1, 1, 0.35, 0), minT: 23, tree: true, gate: 0.08, k: 0.7);

    public static readonly Crop BetelNut = new("betelNut", "betel nut", Resource.StimulantsAndSugar, new(7, 16, 33, 39), new(750, 1500, 3000, 5000), new(1, 1, 0.6, 0.3), minT: 21, tree: true, gate: 0.1, k: 0.7);

    public static readonly Crop Coca = new("coca", "coca", Resource.StimulantsAndSugar, new(14, 17, 23, 27), new(700, 1000, 2100, 4000), new(0, 0, 0.8, 1), tree: true, needs: CropNeed.Highland, gate: 0.15, k: 0.8);

    public static readonly Crop Tobacco = new("tobacco", "tobacco", Resource.StimulantsAndSugar, new(7, 15, 30, 35), new(350, 500, 750, 3000), new(1, 1, 0.6, 0.3), minT: 11, gate: 0.12, k: 0.8);

    // Dyes
    public static readonly Crop Woad = new("woad", "woad", Resource.Dyes, new(5, 14, 22, 28), new(450, 600, 1000, 1500), new(1, 1, 0.6, 0.3), maxT: 14, gate: 0.12, k: 0.7);

    public static readonly Crop Madder = new("madder", "madder", Resource.Dyes, new(8, 16, 26, 32), new(350, 500, 900, 1300), new(1, 1, 0.6, 0.3), minT: 9, maxT: 19, gate: 0.12, k: 0.7);

    public static readonly Crop Weld = new("weld", "weld", Resource.Dyes, new(6, 14, 24, 30), new(400, 500, 900, 1200), new(1, 1, 0.6, 0.3), minT: 7, maxT: 17, gate: 0.1, k: 0.5);

    public static readonly Crop Indigo = new("indigo", "indigo", Resource.Dyes, new(7, 22, 28, 32), new(640, 1300, 1700, 3000), new(1, 1, 0.6, 0.3), minT: 19, gate: 0.15);

    public static readonly Crop Safflower = new("safflower", "safflower", Resource.Dyes, new(5, 20, 32, 45), new(300, 600, 1000, 1400), new(1, 1, 0.6, 0.3), minT: 13, gate: 0.12, k: 0.6);

    public static readonly Crop Henna = new("henna", "henna", Resource.Dyes, new(13, 19, 27, 33), new(250, 500, 1500, 4200), new(1, 1, 0.6, 0.3), minT: 20, tree: true, gate: 0.12, k: 0.6);

    public static readonly Crop Annatto = new("annatto", "annatto", Resource.Dyes, new(15, 20, 28, 36), new(1250, 1500, 2000, 2500), new(1, 1, 0.6, 0.3), minT: 22, tree: true, gate: 0.1, k: 0.6);

    public static readonly Crop RedDyewoods = new("redDyewoods", "red dyewoods", Resource.Dyes, new(7, 26, 32, 46), new(875, 1000, 1900, 2800), new(1, 1, 0.6, 0.3), minT: 22, tree: true, gate: 0.07);

    public static readonly Crop Lac = new("lac", "lac", Resource.Dyes, new(12, 22, 32, 40), new(700, 1000, 1800, 2600), new(1, 1, 0.6, 0.3), minT: 21, tree: true, gate: 0.1, k: 0.7);

    public static readonly Crop Cochineal = new("cochineal", "cochineal", Resource.Dyes, new(10, 18, 26, 30), new(300, 700, 1300, 1700), new(0.6, 0.85, 1, 0.6), minT: 14, tree: true, gate: 0.06);

    /// <summary>The number of the crop, 0 … 107 in the listed order: its index in <see cref="StaticType{T}.All"/>.</summary>
    public int Number { get; }

    /// <summary>The resource the crop counts for.</summary>
    public Resource Resource { get; }

    /// <summary>The trapezoid over the growing-season temperature, °C.</summary>
    public Trapezoid Temperature { get; }

    /// <summary>The trapezoid over the yearly water, mm.</summary>
    public Trapezoid Water { get; }

    /// <summary>The farmland factor by elevation.</summary>
    public Farmland Farmland { get; }

    /// <summary>The lower limit on the yearly mean temperature, °C, if any.</summary>
    public double? MinT { get; }

    /// <summary>The upper limit on the yearly mean temperature, °C, if any.</summary>
    public double? MaxT { get; }

    /// <summary>A tree crop reads tree ground instead of season · soil.</summary>
    public bool Tree { get; }

    /// <summary>What the crop requires of its hamlet.</summary>
    public CropNeed Needs { get; }

    /// <summary>The share of counties where the crop grows at all; 0 when it is not gated.</summary>
    public double Gate { get; }

    /// <summary>The yield factor: 1 when the table leaves it blank.</summary>
    public double K { get; }

    public bool IsGated => Gate > 0;

    /// <summary>The variant of the resource the crop is, with its texts. Its name is the name of the crop.</summary>
    public ResourceVariant Variant => Resource.Variant(Name)!;

    private static Dictionary<Resource, IReadOnlyList<Crop>>? byResource;

    /// <summary>The crops of one resource, in listed order; empty for a resource that is not a crop.</summary>
    public static IReadOnlyList<Crop> Of(Resource resource) =>
        (byResource ??= All.GroupBy(c => c.Resource).ToDictionary(g => g.Key, g => (IReadOnlyList<Crop>)g.ToArray()))
            .GetValueOrDefault(resource, []);

    /// <summary>The seven crop resources, in table order.</summary>
    public static IReadOnlyList<Resource> Resources { get; } =
    [
        Resource.Grain, Resource.Produce, Resource.Orchard, Resource.Fibre,
        Resource.Spices, Resource.StimulantsAndSugar, Resource.Dyes,
    ];

    private Crop(
        string id, string name, Resource resource, Trapezoid temperature, Trapezoid water, Farmland farmland,
        double? minT = null, double? maxT = null, bool tree = false, CropNeed? needs = null,
        double gate = 0, double k = 1) : base(id, name)
    {
        Number = All.Count - 1;
        Resource = resource;
        Temperature = temperature;
        Water = water;
        Farmland = farmland;
        MinT = minT;
        MaxT = maxT;
        Tree = tree;
        Needs = needs ?? CropNeed.None;
        Gate = gate;
        K = k;
    }
}
