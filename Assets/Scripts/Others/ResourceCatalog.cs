internal static class ResourceCatalog
{
	private static readonly int[] CoreSoundIds = { 19, 20, 28, 29, 30, 38 };

	internal static void RegisterPaths()
	{
		RegisterSound();
		RegisterPlant();
		RegisterPrePlant();
		RegisterZombie();
		RegisterPreZombie();
		RegisterBullet();
		RegisterParticle();
		RegisterCoin();
		RegisterSprite();
		RegisterMusic();
		Port41M10Resources.Register();
		foreach (int id in CoreSoundIds)
		{
			GameAPP.audioPrefab.TryGetValue(id, out _);
		}
	}

	private static void RegisterSound()
	{
		GameAPP.audioPrefab.RegisterPath(0, "sound/bullethit/splat");
		GameAPP.audioPrefab.RegisterPath(1, "sound/bullethit/splat2");
		GameAPP.audioPrefab.RegisterPath(2, "sound/bullethit/splat3");
		GameAPP.audioPrefab.RegisterPath(3, "sound/plantshoot/throw");
		GameAPP.audioPrefab.RegisterPath(4, "sound/plantshoot/throw2");
		GameAPP.audioPrefab.RegisterPath(5, "sound/zombiedie/zombie_falling_1");
		GameAPP.audioPrefab.RegisterPath(6, "sound/zombiedie/zombie_falling_2");
		GameAPP.audioPrefab.RegisterPath(7, "sound/zombiedie/limbs_pop");
		GameAPP.audioPrefab.RegisterPath(8, "sound/zombieeat/chomp");
		GameAPP.audioPrefab.RegisterPath(9, "sound/zombieeat/chomp2");
		GameAPP.audioPrefab.RegisterPath(10, "sound/zombieeat/chompsoft");
		GameAPP.audioPrefab.RegisterPath(11, "sound/zombieeat/gulp");
		GameAPP.audioPrefab.RegisterPath(12, "sound/bullethit/plastichit");
		GameAPP.audioPrefab.RegisterPath(13, "sound/bullethit/plastichit2");
		GameAPP.audioPrefab.RegisterPath(14, "sound/bullethit/shieldhit");
		GameAPP.audioPrefab.RegisterPath(15, "sound/bullethit/shieldhit2");
		GameAPP.audioPrefab.RegisterPath(16, "sound/collectitem/points");
		GameAPP.audioPrefab.RegisterPath(17, "sound/collectitem/coin");
		GameAPP.audioPrefab.RegisterPath(18, "sound/collectitem/coin");
		GameAPP.audioPrefab.RegisterPath(19, "sound/bottonandputdown/tap", core: true);
		GameAPP.audioPrefab.RegisterPath(20, "sound/bottonandputdown/tap2", core: true);
		GameAPP.audioPrefab.RegisterPath(21, "sound/bottonandputdown/shovel");
		GameAPP.audioPrefab.RegisterPath(22, "sound/placeplant/plant");
		GameAPP.audioPrefab.RegisterPath(23, "sound/placeplant/plant2");
		GameAPP.audioPrefab.RegisterPath(24, "sound/placeplant/plant_water");
		GameAPP.audioPrefab.RegisterPath(25, "sound/placeplant/seedlift");
		GameAPP.audioPrefab.RegisterPath(26, "sound/clickfail/buzzer");
		GameAPP.audioPrefab.RegisterPath(27, "sound/bottonandputdown/bleep");
		GameAPP.audioPrefab.RegisterPath(28, "sound/bottonandputdown/gravebutton", core: true);
		GameAPP.audioPrefab.RegisterPath(29, "sound/bottonandputdown/buttonclick", core: true);
		GameAPP.audioPrefab.RegisterPath(30, "sound/bottonandputdown/pause", core: true);
		GameAPP.audioPrefab.RegisterPath(31, "sound/textsound/readysetplant");
		GameAPP.audioPrefab.RegisterPath(32, "sound/textsound/hugewave");
		GameAPP.audioPrefab.RegisterPath(33, "sound/textsound/finalwave");
		GameAPP.audioPrefab.RegisterPath(34, "sound/textsound/awooga");
		GameAPP.audioPrefab.RegisterPath(35, "sound/textsound/siren");
		GameAPP.audioPrefab.RegisterPath(37, "sound/award/lightfill");
		GameAPP.audioPrefab.RegisterPath(38, "sound/bottonandputdown/roll_in", core: true);
		GameAPP.audioPrefab.RegisterPath(39, "sound/bomb/reverse_explosion");
		GameAPP.audioPrefab.RegisterPath(40, "sound/bomb/cherrybomb");
		GameAPP.audioPrefab.RegisterPath(41, "sound/bomb/doomshroom");
		GameAPP.audioPrefab.RegisterPath(42, "sound/bomb/jalapeno");
		GameAPP.audioPrefab.RegisterPath(43, "sound/bomb/explosion");
		GameAPP.audioPrefab.RegisterPath(44, "sound/zombie/newspaper_rip");
		GameAPP.audioPrefab.RegisterPath(45, "sound/zombie/newspaper_rarrgh");
		GameAPP.audioPrefab.RegisterPath(46, "sound/zombie/newspaper_rarrgh2");
		GameAPP.audioPrefab.RegisterPath(47, "sound/bomb/potato_mine");
		GameAPP.audioPrefab.RegisterPath(48, "sound/plant/dirt_rise");
		GameAPP.audioPrefab.RegisterPath(49, "sound/plant/bigchomp");
		GameAPP.audioPrefab.RegisterPath(50, "sound/zombie/grassstep");
		GameAPP.audioPrefab.RegisterPath(51, "sound/zombie/polevault");
		GameAPP.audioPrefab.RegisterPath(52, "sound/lose/losemusic");
		GameAPP.audioPrefab.RegisterPath(53, "sound/plant/bowling");
		GameAPP.audioPrefab.RegisterPath(54, "sound/plant/bowlingimpact");
		GameAPP.audioPrefab.RegisterPath(55, "sound/plant/bowlingimpact2");
		GameAPP.audioPrefab.RegisterPath(56, "sound/plant/plantgrow");
		GameAPP.audioPrefab.RegisterPath(57, "sound/plant/puff");
		GameAPP.audioPrefab.RegisterPath(58, "sound/plant/fume");
		GameAPP.audioPrefab.RegisterPath(59, "sound/fire/ignite");
		GameAPP.audioPrefab.RegisterPath(60, "sound/fire/ignite2");
		GameAPP.audioPrefab.RegisterPath(61, "sound/fire/firepea");
		GameAPP.audioPrefab.RegisterPath(62, "sound/plant/floop");
		GameAPP.audioPrefab.RegisterPath(63, "sound/plant/mindcontrolled");
		GameAPP.audioPrefab.RegisterPath(64, "sound/zombie/bonk");
		GameAPP.audioPrefab.RegisterPath(65, "sound/item/fertilizer");
		GameAPP.audioPrefab.RegisterPath(66, "sound/item/prize");
		GameAPP.audioPrefab.RegisterPath(67, "sound/zombie/frozen");
		GameAPP.audioPrefab.RegisterPath(68, "sound/plant/snow_pea_sparkles");
		GameAPP.audioPrefab.RegisterPath(69, "sound/zombie/dancer");
		GameAPP.audioPrefab.RegisterPath(70, "sound/bomb/SmallDoom");
		GameAPP.audioPrefab.RegisterPath(71, "sound/placeplant/plant_water");
		GameAPP.audioPrefab.RegisterPath(72, "sound/plant/squash_hmm");
		GameAPP.audioPrefab.RegisterPath(73, "sound/plant/squash_hmm2");
		GameAPP.audioPrefab.RegisterPath(74, "sound/plant/gargantuar_thump");
		GameAPP.audioPrefab.RegisterPath(75, "sound/zombie/zombiesplash");
		GameAPP.audioPrefab.RegisterPath(76, "sound/zombie/zamboni");
		GameAPP.audioPrefab.RegisterPath(77, "sound/zombie/balloon_pop");
		GameAPP.audioPrefab.RegisterPath(78, "sound/zombie/dolphin_appears");
		GameAPP.audioPrefab.RegisterPath(79, "sound/zombie/dolphin_before_jumping");
		GameAPP.audioPrefab.RegisterPath(80, "sound/girl/Cattail_hit");
		GameAPP.audioPrefab.RegisterPath(81, "sound/girl/Cattail_Plant1");
		GameAPP.audioPrefab.RegisterPath(82, "sound/girl/Cattail_Plant2");
		GameAPP.audioPrefab.RegisterPath(83, "sound/plant/magnetshroom");
		GameAPP.audioPrefab.RegisterPath(84, "music/winmusic");
	}

	private static void RegisterPlant()
	{
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Peashooter, "plants/peashooter/PeashooterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SunFlower, "plants/sunflower/SunflowerPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.CherryBomb, "plants/cherrybomb/CherryBombPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.WallNut, "plants/wallnut/WallNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PotatoMine, "plants/potatomine/PotatoMinePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Chomper, "plants/chomper/ChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SmallPuff, "plants/smallpuff/SmallPuffPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.FumeShroom, "plants/fumeshroom/FumeShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.HypnoShroom, "plants/hypnoshroom/HypnoShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ScaredyShroom, "plants/scaredyshroom/ScaredyShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceShroom, "plants/iceshroom/IceShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.DoomShroom, "plants/doomshroom/DoomShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.LilyPad, "plants/lilypad/LilyPadPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Squash, "plants/squash/SquashPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ThreePeater, "plants/threepeater/ThreePeaterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Tanglekelp, "plants/tanglekelp/TanglekelpPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Jalapeno, "plants/jalapeno/JalapenoPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Caltrop, "plants/caltrop/CaltropPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.TorchWood, "plants/torchwood/TorchWoodPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.BigSunNut, "plants/travel/supersunnut/BigSunNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.CattailGirl, "plants/uniqueplants/plantgirls/cattail/CattailPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Wheat, "plants/uniqueplants/wheat/WheatPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.EndoFlame, "plants/uniqueplants/endoflame/EndoFlamePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.BigWallNut, "plants/wallnut/BigWallNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Present, "plants/present/PresentPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.HypnoEmperor, "plants/travel/hyponot/HypnoEmperorPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.UltimateGatling, "plants/ultimategatling/UltimateGatlingPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.UltimateTorch, "plants/torchwood/ultimatetorch/UltimateTorchPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.UltimateChomper, "plants/_mixer/superchomper/UltimateChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.UltimateFume, "plants/_mixer/icedoomfume/FinalFumePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SuperSunNut, "plants/travel/supersunnut/SuperSunNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ObsidianSpike, "plants/travel/obsidianspike/ObsidianSpikePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PeaSunFlower, "plants/_mixer/peasunflower/PeaSunFlowerPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Cherryshooter, "plants/_mixer/cherryshooter/CherryshooterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SunBomb, "plants/_mixer/sunbomb/SunBombPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.CherryNut, "plants/_mixer/cherrynut/CherryNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PeaNut, "plants/_mixer/nutshooter/NutShooterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SuperCherryShooter, "plants/_mixer/supercherryshooter/SuperCherryShooterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SunNut, "plants/_mixer/sunnut/SunNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PeaMine, "plants/_mixer/peamine/PeaMinePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.DoubleCherry, "plants/_mixer/doublecherry/DoubleCherryPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SunMine, "plants/_mixer/sunmine/SunMinePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PotatoNut, "plants/_mixer/potatonut/PotatoNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PeaChomper, "plants/_mixer/peachomper/PeaChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.NutChomper, "plants/_mixer/nutchomper/NutChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SuperChomper, "plants/_mixer/superchomper/SuperChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SunChomper, "plants/_mixer/sunchomper/SunChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PotatoChomper, "plants/_mixer/potatochomper/PotatoChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.CherryChomper, "plants/_mixer/cherrychomper/CherryChomperPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.CherryGatling, "plants/_mixer/cherrygatlingpea/CherryGatlingPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PeaPuff, "plants/_mixer/peasmallpuff/PeaSmallPuffPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.DoublePuff, "plants/_mixer/doublepuff/DoublePuffPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IronPea, "plants/_mixer/ironpea/IronPeaPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PuffNut, "plants/_mixer/puffnut/PuffNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.HypnoPuff, "plants/_mixer/hypnopuff/HypnoPuffPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.HypnoFume, "plants/_mixer/hypnofume/HypnoFumePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ScaredyHypno, "plants/_mixer/scaredyhypno/ScaredyHypnoPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ScaredFume, "plants/_mixer/scaredfume/ScaredFumePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SuperHypno, "plants/_mixer/superhypno/SuperHypnoPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.TallNut, "plants/tallnut/TallNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.TallNutFootball, "plants/tallnut/TallNutFootballPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IronNut, "plants/wallnut/IronNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.DoubleShooter, "plants/doublepea/DoubleShooterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SunShroom, "plants/sunshroom/SunShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.GatlingPea, "plants/gatlingpea/GatlingPeaPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.TwinFlower, "plants/twinflower/TwinFlowerPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SnowPeaShooter, "plants/showpeashooter/SnowPeashooterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IcePuff, "plants/_mixer/icepuff/IcePuffPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SmallIceShroom, "plants/_mixer/smalliceshroom/SmallIceShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceFumeShroom, "plants/_mixer/icefumeshroom/IceFumeShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceScaredyShroom, "plants/_mixer/icescaredyshroom/IceScaredyShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.TallIceNut, "plants/tallnut/TallIceNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceDoom, "plants/_mixer/icedoom/IceDoomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceHypno, "plants/_mixer/icehypno/IceHypnoPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ScaredyDoom, "plants/_mixer/scaredydoom/ScaredyDoomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.DoomFume, "plants/_mixer/doomfume/DoomFumePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.PuffDoom, "plants/_mixer/doompuff/PuffDoomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.HypnoDoom, "plants/_mixer/hypnodoom/HypnoDoomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SuperFume, "plants/_mixer/icedoomfume/IceDoomFumePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ThreeSquash, "plants/_mixer/threesquash/ThreeSquashPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.CaltropNut, "plants/wallnut/caltropnut/CaltropNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Jalakelp, "plants/_mixer/jalatang/JalatangPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Squashkelp, "plants/_mixer/squashtang/SquashtangPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.Threekelp, "plants/_mixer/threetang/ThreetangPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SuperTorch, "plants/torchwood/supertorch/SuperTorchPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.JalaTorch, "plants/torchwood/jalatorch/JalaTorchPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.JalaSquash, "plants/squash/JalaSquashPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ThreeTorch, "plants/_mixer/threetorch/ThreeTorchPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.KelpTorch, "plants/_mixer/kelptorch/KelpTorchPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.FireSquash, "plants/squash/FireSquashPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.DarkThreePeater, "plants/threepeater/DarkThreePeaterPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SquashTorch, "plants/torchwood/SquashTorchPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SpikeRock, "plants/caltrop/spikerock/SpikerockPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.TorchSpike, "plants/caltrop/firespike/FireSpikePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.JalaCaltrop, "plants/caltrop/jalaspike/JalaSpikePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SquashSpike, "plants/caltrop/squashspike/SquashSpikePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.ThreeSpike, "plants/caltrop/threespike/ThreeSpikePrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.GatlingPuff, "plants/_mixer/doublepuff/GatlingPuffPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.SuperKelp, "plants/_mixer/superkelp/SuperKelpPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.CattailPlant, "plants/cattailplant/CattailPlantPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceCattail, "plants/cattailplant/IceCattailPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.FireCattail, "plants/cattailplant/FireCattailPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.GloomShroom, "plants/gloomshroom/GloomShroomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.FireGloom, "plants/gloomshroom/FireGloomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceGloom, "plants/gloomshroom/IceGloomPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.TallFireNut, "plants/tallnut/TallFireNutPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.IceSpikeRock, "plants/caltrop/spikerock/IceSpikerockPrefab");
		GameAPP.plantPrefab.RegisterPath((int)MixData.PlantType.FireSpikeRock, "plants/caltrop/spikerock/FireSpikerockPrefab");
	}

	private static void RegisterPrePlant()
	{
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Peashooter, "plants/peashooter/PeaShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SunFlower, "plants/sunflower/SunflowerPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.CherryBomb, "plants/cherrybomb/CherryBombPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.WallNut, "plants/wallnut/WallNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PotatoMine, "plants/potatomine/PotatoMinePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Chomper, "plants/chomper/ChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SmallPuff, "plants/smallpuff/SmallPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.FumeShroom, "plants/fumeshroom/FumeShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.HypnoShroom, "plants/hypnoshroom/HypnoShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ScaredyShroom, "plants/scaredyshroom/ScaredyShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceShroom, "plants/iceshroom/IceShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.DoomShroom, "plants/doomshroom/DoomShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.LilyPad, "plants/lilypad/LilyPadPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Squash, "plants/squash/SquashPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ThreePeater, "plants/threepeater/ThreePeaterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Tanglekelp, "plants/tanglekelp/TanglekelpPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Jalapeno, "plants/jalapeno/JalapenoPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Caltrop, "plants/caltrop/CaltropPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.TorchWood, "plants/torchwood/TorchWoodPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.CattailGirl, "plants/uniqueplants/plantgirls/cattail/CattailPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Wheat, "plants/uniqueplants/wheat/WheatPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.EndoFlame, "plants/uniqueplants/endoflame/EndoFlamePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Present, "plants/present/PresentPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.HypnoEmperor, "plants/travel/hyponot/HypnoEmperorPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.UltimateGatling, "plants/ultimategatling/UltimateGatlingPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.UltimateTorch, "plants/torchwood/ultimatetorch/UltimateTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.UltimateChomper, "plants/_mixer/superchomper/UltimateChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.UltimateFume, "plants/_mixer/icedoomfume/FinalFumePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SuperSunNut, "plants/travel/supersunnut/SuperSunNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ObsidianSpike, "plants/travel/obsidianspike/ObsidianSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PeaSunFlower, "plants/_mixer/peasunflower/PeaSunFlowerPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Cherryshooter, "plants/_mixer/cherryshooter/CherryShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SunBomb, "plants/_mixer/sunbomb/SunBombPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.CherryNut, "plants/_mixer/cherrynut/CherryNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PeaNut, "plants/_mixer/nutshooter/NutShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SuperCherryShooter, "plants/_mixer/supercherryshooter/SuperCherryShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SunNut, "plants/_mixer/sunnut/SunNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PeaMine, "plants/_mixer/peamine/PeaMinePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.DoubleCherry, "plants/_mixer/doublecherry/DoubleCherryPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SunMine, "plants/_mixer/sunmine/SunMinePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PotatoNut, "plants/_mixer/potatonut/PotatoNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PeaChomper, "plants/_mixer/peachomper/PeaChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.NutChomper, "plants/_mixer/nutchomper/NutChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SuperChomper, "plants/_mixer/superchomper/SuperChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SunChomper, "plants/_mixer/sunchomper/SunChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PotatoChomper, "plants/_mixer/potatochomper/PotatoChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.CherryChomper, "plants/_mixer/cherrychomper/CherryChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.CherryGatling, "plants/_mixer/cherrygatlingpea/CherryGatlingPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PeaPuff, "plants/_mixer/peasmallpuff/PeaSmallPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.DoublePuff, "plants/_mixer/doublepuff/DoublePuffPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IronPea, "plants/_mixer/ironpea/IronPeaPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PuffNut, "plants/_mixer/puffnut/PuffNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.HypnoPuff, "plants/_mixer/hypnopuff/HypnoPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.HypnoFume, "plants/_mixer/hypnofume/HypnoFumePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ScaredyHypno, "plants/_mixer/scaredyhypno/ScaredyHypnoPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ScaredFume, "plants/_mixer/scaredfume/ScaredFumePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SuperHypno, "plants/_mixer/superhypno/SuperHypnoPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.TallNut, "plants/tallnut/TallNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.TallNutFootball, "plants/tallnut/TallNutFootballPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IronNut, "plants/wallnut/IronNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.DoubleShooter, "plants/doublepea/DoubleShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SunShroom, "plants/sunshroom/SunShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.GatlingPea, "plants/gatlingpea/GatlingPeaPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.TwinFlower, "plants/twinflower/TwinFlowerPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SnowPeaShooter, "plants/showpeashooter/SnowPeaShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IcePuff, "plants/_mixer/icepuff/IcePuffPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SmallIceShroom, "plants/_mixer/smalliceshroom/SmallIceShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceFumeShroom, "plants/_mixer/icefumeshroom/IceFumeShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceScaredyShroom, "plants/_mixer/icescaredyshroom/IceScaredyShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.TallIceNut, "plants/tallnut/TallIceNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceDoom, "plants/_mixer/icedoom/IceDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceHypno, "plants/_mixer/icehypno/IceHypnoPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ScaredyDoom, "plants/_mixer/scaredydoom/ScaredyDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.DoomFume, "plants/_mixer/doomfume/DoomFumePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.PuffDoom, "plants/_mixer/doompuff/PuffDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.HypnoDoom, "plants/_mixer/hypnodoom/HypnoDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SuperFume, "plants/_mixer/icedoomfume/IceDoomFumePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ThreeSquash, "plants/_mixer/threesquash/ThreeSquashPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.CaltropNut, "plants/wallnut/caltropnut/CaltropNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Jalakelp, "plants/_mixer/jalatang/JalatangPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Squashkelp, "plants/_mixer/squashtang/SquashtangPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.Threekelp, "plants/_mixer/threetang/ThreetangPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SuperTorch, "plants/torchwood/supertorch/SuperTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.JalaTorch, "plants/torchwood/jalatorch/JalaTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.JalaSquash, "plants/squash/JalaSquashPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ThreeTorch, "plants/_mixer/threetorch/ThreeTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.KelpTorch, "plants/_mixer/kelptorch/KelpTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.FireSquash, "plants/squash/FireSquashPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.DarkThreePeater, "plants/threepeater/DarkThreePeaterPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SquashTorch, "plants/torchwood/SquashTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SpikeRock, "plants/caltrop/spikerock/SpikeRockPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.TorchSpike, "plants/caltrop/firespike/FireSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.JalaCaltrop, "plants/caltrop/jalaspike/JalaSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SquashSpike, "plants/caltrop/squashspike/SquashSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.ThreeSpike, "plants/caltrop/threespike/ThreeSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.GatlingPuff, "plants/_mixer/doublepuff/GatlingPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.SuperKelp, "plants/_mixer/superkelp/SuperKelpPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.CattailPlant, "plants/cattailplant/CattailPlantPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceCattail, "plants/cattailplant/IceCattailPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.FireCattail, "plants/cattailplant/FireCattailPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.GloomShroom, "plants/gloomshroom/GloomShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.FireGloom, "plants/gloomshroom/FireGloomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceGloom, "plants/gloomshroom/IceGloomPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.TallFireNut, "plants/tallnut/TallFireNutPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.IceSpikeRock, "plants/caltrop/spikerock/IceSpikeRockPreview");
		GameAPP.prePlantPrefab.RegisterPath((int)MixData.PlantType.FireSpikeRock, "plants/caltrop/spikerock/FireSpikeRockPreview");
	}

	private static void RegisterZombie()
	{
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.NormalZombie, "zombies/zombie/Zombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.FlagZombie, "zombies/_prefab/FlagZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.ConeZombie, "zombies/zombie/ConeZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.PolevaulterZombie, "zombies/zombie_polevaulter/PolevaulterZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.BucketZombie, "zombies/zombie/BucketZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.PaperZombie, "zombies/paperzombie/PaperZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DancePolZombie, "zombies/zombie_polevaulter/dance/DancePolevaulterPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DancePolZombie2, "zombies/zombie_polevaulter/dance/DancePolevaulter2Prefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DoorZombie, "zombies/door/ZombieDoor");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.FootballZombie, "zombies/zombie_football/Zombie_footballPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.JacksonZombie, "zombies/zombie_jackson/Zombie_JacksonPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.ZombieDuck, "zombies/zombie/inwater/ZombieDuck");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.ConeZombieDuck, "zombies/zombie/inwater/ZombieDuckCone");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.BucketZombieDuck, "zombies/zombie/inwater/ZombieDuckBucket");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.SubmarineZombie, "zombies/submarinezombie/SubmarineZombiePrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.ElitePaperZombie, "zombies/paperzombie/PaperZombie95");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DriverZombie, "zombies/zombie_driver/ZombieDriverPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.SnorkleZombie, "zombies/zombie_snorkle/Zombie_snorklePrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.SuperDriver, "zombies/zombie_driver/superdriver/SuperDriverPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.Dolphinrider, "zombies/zombie_dolphinrider/DolphinriderPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DrownZombie, "zombies/zombie_drown/DrownZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DollDiamond, "zombies/zombie/DollDiamondZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DollGold, "zombies/zombie/DollGoldZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.DollSilver, "zombies/zombie/DollSilverZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.PeaShooterZombie, "zombies/plantzombie/PeaShooterZ");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.CherryShooterZombie, "zombies/plantzombie/CherryShooterZ");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.SuperCherryShooterZombie, "zombies/plantzombie/SuperCherryZ");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.WallNutZombie, "zombies/plantzombie/WallNutZ");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.CherryPaperZombie, "zombies/plantzombie/paper/CherryPaper");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.RandomZombie, "zombies/zombie/RandomZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.BucketNutZombie, "zombies/plantzombie/BucketNutZ");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.CherryNutZombie, "zombies/plantzombie/cherrynutz/CherryNutZ");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.IronPeaZombie, "zombies/plantzombie/ironpeaz/IronPeaZPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.TallNutFootballZombie, "zombies/zombie_football/tallnutfootballz/TallNutFootballZPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.RandomPlusZombie, "zombies/zombie/RandomPlusZombie");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.TallIceNutZombie, "zombies/plantzombie/tallicenutz/TallIceNutZ");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.SuperSubmarine, "zombies/intravel/supersubmarine/SuperSubmarinePrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.JacksonDriver, "zombies/intravel/jacksondriver/JacksonDriverPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.FootballDrown, "zombies/intravel/footballdrown/FootballDrownPrefab");
		GameAPP.zombiePrefab.RegisterPath((int)ZombieType.CherryPaperZ95, "zombies/intravel/cherrypaper95/CherryPaper95");
	}

	private static void RegisterPreZombie()
	{
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.NormalZombie, "zombies/zombie/ZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.FlagZombie, "zombies/zombie/ZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.ConeZombie, "zombies/zombie/ConeZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.PolevaulterZombie, "zombies/zombie_polevaulter/PolevaulterZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.BucketZombie, "zombies/zombie/BucketZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.PaperZombie, "zombies/paperzombie/PaperZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.DoorZombie, "zombies/door/ZombieDoorPreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.FootballZombie, "zombies/zombie_football/Zombie_footballPreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.JacksonZombie, "zombies/zombie_jackson/Zombie_JacksonPreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.SubmarineZombie, "zombies/submarinezombie/SubmarineZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.DriverZombie, "zombies/zombie_driver/ZombieDriverPreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.SnorkleZombie, "zombies/zombie_snorkle/Zombie_snorklePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.Dolphinrider, "zombies/zombie_dolphinrider/DolphinriderPreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.CherryPaperZombie, "zombies/plantzombie/paper/CherryPaperPreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.RandomZombie, "zombies/zombie/RandomZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath((int)ZombieType.TallNutFootballZombie, "zombies/zombie_football/tallnutfootballz/TallNutFootballZPreview");
	}

	private static void RegisterBullet()
	{
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_pea, "bullet/prefabs/ProjectilePea");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_cherry, "bullet/prefabs/CherryBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_nut, "bullet/prefabs/NutBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_superCherry, "bullet/prefabs/SuperCherryBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_zombieBlock, "bullet/prefabs/zombieblock1");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_zombieBlock2, "bullet/prefabs/zombieblock2");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_zombieBlock3, "bullet/prefabs/zombieblock3");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_potato, "bullet/prefabs/ProjectilePotato");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_smallSun, "bullet/prefabs/BulletSun");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_puff, "bullet/prefabs/Puff");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_puffPea, "bullet/prefabs/PuffPea");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_ironPea, "bullet/prefabs/ProjectileIronPea");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_threeSpike, "bullet/threespikebullet/ThreeSpikeBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_puffRandomColor, "bullet/prefabs/PuffRandomColor");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_puffLove, "bullet/prefabs/PuffLove");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_snowPea, "bullet/prefabs/ProjectileSnowPea");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_snowPuffPea, "bullet/prefabs/PuffSnowPea");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_iceSpark, "bullet/prefabs/ProjectileIcicle");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_smallIceSpark, "bullet/prefabs/ProjectileIcicleSmall");
		GameAPP.bulletPrefab.RegisterPath(CreateBullet.FirePuffPeaArt, "bullet/prefabs/FirePuffPea");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_magicTrack, "bullet/prefabs/TrackBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_snowPuff, "bullet/prefabs/PuffSnow");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_blackPuff, "bullet/prefabs/PuffBlack");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_doom, "bullet/prefabs/DoomBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_iceDoom, "bullet/prefabs/IceDoomBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_firePea_yellow, "bullet/prefabs/FirePea1");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_firePea_orange, "bullet/prefabs/FirePea2");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_firePea_red, "bullet/prefabs/FirePea3");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_squash, "bullet/prefabs/SquashBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_kelp, "bullet/prefabs/TangkelpBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_fireKelp, "bullet/prefabs/FirekelpBullet");
		GameAPP.bulletPrefab.RegisterPath(31, "bullet/firecherryan/FireCherry");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_squashKelp, "bullet/prefabs/SquashKelpBullet");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_normalTrack, "bullet/prefabs/ProjectileCactus");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_iceTrack, "bullet/prefabs/ProjectileIceCactus");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_fireTrack, "bullet/prefabs/ProjectileFireCactus");
		GameAPP.bulletPrefab.RegisterPath((int)CreateBullet.BulletType.Bullet_cherrySquash, "bullet/prefabs/CherrySquashBullet");
	}

	private static void RegisterParticle()
	{
		GameAPP.particlePrefab.RegisterPath(0, "particle/prefabs/PeaSplat");
		GameAPP.particlePrefab.RegisterPath(1, "particle/prefabs/Dirt");
		GameAPP.particlePrefab.RegisterPath(2, "particle/prefabs/BombCloud");
		GameAPP.particlePrefab.RegisterPath(3, "particle/prefabs/SunBombCloud");
		GameAPP.particlePrefab.RegisterPath(4, "particle/prefabs/CherrySplat");
		GameAPP.particlePrefab.RegisterPath(5, "particle/prefabs/NutPartical");
		GameAPP.particlePrefab.RegisterPath(6, "particle/prefabs/CherryNutPartical");
		GameAPP.particlePrefab.RegisterPath(7, "particle/prefabs/NutSplat");
		GameAPP.particlePrefab.RegisterPath(8, "particle/prefabs/PotaoParticle");
		GameAPP.particlePrefab.RegisterPath(9, "particle/prefabs/PotatoRise");
		GameAPP.particlePrefab.RegisterPath(10, "particle/prefabs/GreenCherrySplat");
		GameAPP.particlePrefab.RegisterPath(11, "particle/prefabs/RandomCloud");
		GameAPP.particlePrefab.RegisterPath(12, "particle/prefabs/ZombieBlockSplat");
		GameAPP.particlePrefab.RegisterPath(13, "particle/prefabs/PurpleNutDust");
		GameAPP.particlePrefab.RegisterPath(14, "particle/prefabs/BombCloudSmall");
		GameAPP.particlePrefab.RegisterPath(15, "particle/prefabs/PotatoSplat");
		GameAPP.particlePrefab.RegisterPath(16, "particle/prefabs/Health");
		GameAPP.particlePrefab.RegisterPath(17, "particle/prefabs/PuffSplat");
		GameAPP.particlePrefab.RegisterPath(18, "particle/prefabs/IronPeaSplat");
		GameAPP.particlePrefab.RegisterPath(19, "particle/prefabs/Fume");
		GameAPP.particlePrefab.RegisterPath(20, "particle/prefabs/MindControl");
		GameAPP.particlePrefab.RegisterPath(21, "particle/prefabs/FumeColorful");
		GameAPP.particlePrefab.RegisterPath(22, "particle/prefabs/FumeColorful2");
		GameAPP.particlePrefab.RegisterPath(23, "particle/prefabs/Star");
		GameAPP.particlePrefab.RegisterPath(24, "particle/prefabs/SnowPeaSplat");
		GameAPP.particlePrefab.RegisterPath(25, "particle/prefabs/Doom");
		GameAPP.particlePrefab.RegisterPath(26, "particle/prefabs/PuffBlackSplat");
		GameAPP.particlePrefab.RegisterPath(27, "particle/prefabs/DoomSplat");
		GameAPP.particlePrefab.RegisterPath(28, "particle/prefabs/IceDoomSplat");
		GameAPP.particlePrefab.RegisterPath(29, "particle/prefabs/IceDoom");
		GameAPP.particlePrefab.RegisterPath(30, "particle/prefabs/FumeIce");
		GameAPP.particlePrefab.RegisterPath(31, "particle/prefabs/FumeDoom");
		GameAPP.particlePrefab.RegisterPath(32, "particle/prefabs/WaterSplats");
		GameAPP.particlePrefab.RegisterPath(33, "particle/prefabs/Fire");
		GameAPP.particlePrefab.RegisterPath(34, "particle/prefabs/MachineExplode");
		GameAPP.particlePrefab.RegisterPath(35, "particle/prefabs/FireFree");
		GameAPP.particlePrefab.RegisterPath(36, "particle/prefabs/MachineExplodeRed");
		GameAPP.particlePrefab.RegisterPath(37, "particle/prefabs/Gloom");
		GameAPP.particlePrefab.RegisterPath(38, "particle/prefabs/GloomFire");
		GameAPP.particlePrefab.RegisterPath(39, "particle/prefabs/GloomIce");
	}

	private static void RegisterSprite()
	{
		GameAPP.spritePrefab.RegisterPath(0, "zombies/image/reanim/Zombie_outerarm_upper2");
		GameAPP.spritePrefab.RegisterPath(1, "zombies/image/reanim/Zombie_cone2");
		GameAPP.spritePrefab.RegisterPath(2, "zombies/image/reanim/Zombie_cone3");
		GameAPP.spritePrefab.RegisterPath(3, "zombies/image/reanim/Zombie_bucket2");
		GameAPP.spritePrefab.RegisterPath(4, "zombies/image/reanim/Zombie_bucket3");
		GameAPP.spritePrefab.RegisterPath(5, "zombies/paperzombie/paper_bone");
		GameAPP.spritePrefab.RegisterPath(6, "zombies/paperzombie/paper2");
		GameAPP.spritePrefab.RegisterPath(7, "zombies/paperzombie/paper3");
		GameAPP.spritePrefab.RegisterPath(8, "plants/wallnut/crackedA");
		GameAPP.spritePrefab.RegisterPath(9, "plants/wallnut/crackedB");
		GameAPP.spritePrefab.RegisterPath(10, "zombies/plantzombie/paper/CherryPaper1");
		GameAPP.spritePrefab.RegisterPath(11, "zombies/plantzombie/paper/CherryPaper2");
		GameAPP.spritePrefab.RegisterPath(12, "zombies/zombie/Zombie_cone2");
		GameAPP.spritePrefab.RegisterPath(13, "zombies/zombie/Zombie_cone3");
		GameAPP.spritePrefab.RegisterPath(14, "zombies/plantzombie/ironNut2");
		GameAPP.spritePrefab.RegisterPath(15, "zombies/plantzombie/ironNut3");
		GameAPP.spritePrefab.RegisterPath(16, "plants/_mixer/cherrynut/crack1");
		GameAPP.spritePrefab.RegisterPath(17, "plants/_mixer/cherrynut/crack2");
		GameAPP.spritePrefab.RegisterPath(18, "zombies/door/Zombie_screendoor2");
		GameAPP.spritePrefab.RegisterPath(19, "zombies/door/Zombie_screendoor3");
		GameAPP.spritePrefab.RegisterPath(20, "zombies/zombie_football/Zombie_football_helmet2");
		GameAPP.spritePrefab.RegisterPath(21, "zombies/zombie_football/Zombie_football_helmet3");
		GameAPP.spritePrefab.RegisterPath(22, "zombies/zombie_football/tallnutfootballz/tnf2");
		GameAPP.spritePrefab.RegisterPath(23, "zombies/zombie_football/tallnutfootballz/tnf3");
		GameAPP.spritePrefab.RegisterPath(24, "zombies/zombie/Gold2");
		GameAPP.spritePrefab.RegisterPath(25, "zombies/zombie/Gold3");
		GameAPP.spritePrefab.RegisterPath(26, "zombies/zombie_jackson/Zombie_Jackson_outerarm_upper2");
		GameAPP.spritePrefab.RegisterPath(27, "zombies/plantzombie/tallicenutz/TallIceCracked1");
		GameAPP.spritePrefab.RegisterPath(28, "zombies/plantzombie/tallicenutz/TallIceCracked2");
		GameAPP.spritePrefab.RegisterPath(29, "zombies/zombie_driver/Zombie_zamboni_1_damage1");
		GameAPP.spritePrefab.RegisterPath(30, "zombies/zombie_driver/Zombie_zamboni_1_damage2");
		GameAPP.spritePrefab.RegisterPath(31, "zombies/zombie_driver/Zombie_zamboni_2_damage2");
		GameAPP.spritePrefab.RegisterPath(32, "zombies/zombie_driver/Zombie_zamboni_2_damage2");
		GameAPP.spritePrefab.RegisterPath(33, "zombies/zombie_driver/superdriver/body_dmg1");
		GameAPP.spritePrefab.RegisterPath(34, "zombies/zombie_driver/superdriver/lower_dmg1");
		GameAPP.spritePrefab.RegisterPath(35, "zombies/zombie_driver/superdriver/body_dmg2");
		GameAPP.spritePrefab.RegisterPath(36, "zombies/zombie_driver/superdriver/lower_dmg2");
		GameAPP.spritePrefab.RegisterPath(37, "zombies/zombie_driver/superdriver/below_dmg");
		GameAPP.spritePrefab.RegisterPath(38, "zombies/paperzombie/paper_bone1");
		GameAPP.spritePrefab.RegisterPath(39, "bullet/fireironpea");
		GameAPP.spritePrefab.RegisterPath(40, "zombies/intravel/footballdrown/dmg1");
		GameAPP.spritePrefab.RegisterPath(41, "zombies/intravel/footballdrown/dmg2");
		GameAPP.spritePrefab.RegisterPath(42, "zombies/paperzombie/book2");
		GameAPP.spritePrefab.RegisterPath(43, "zombies/paperzombie/book3");
		GameAPP.spritePrefab.RegisterPath(44, "zombies/zombie/DiamondDoll2");
		GameAPP.spritePrefab.RegisterPath(45, "zombies/zombie/DiamondDoll3");
		GameAPP.spritePrefab.RegisterPath(46, "zombies/zombie/GoldDoll2");
		GameAPP.spritePrefab.RegisterPath(47, "zombies/zombie/GoldDoll3");
		GameAPP.spritePrefab.RegisterPath(48, "zombies/zombie/SilverDoll2");
		GameAPP.spritePrefab.RegisterPath(49, "zombies/zombie/SilverDoll3");
		GameAPP.spritePrefab.RegisterPath(50, "bullet/colorfulpuffs/ColorfulPuff1");
		GameAPP.spritePrefab.RegisterPath(51, "bullet/colorfulpuffs/ColorfulPuff2");
		GameAPP.spritePrefab.RegisterPath(52, "bullet/colorfulpuffs/ColorfulPuff3");
		GameAPP.spritePrefab.RegisterPath(53, "bullet/colorfulpuffs/ColorfulPuff4");
		GameAPP.spritePrefab.RegisterPath(54, "bullet/colorfulpuffs/ColorfulPuff5");
		GameAPP.spritePrefab.RegisterPath(55, "bullet/colorfulpuffs/ColorfulPuff6");
		GameAPP.spritePrefab.RegisterPath(56, "bullet/colorfulpuffs/ColorfulPuff7");
	}

	private static void RegisterCoin()
	{
		GameAPP.coinPrefab.RegisterPath((int)ItemType.NormalSun, "items/sun/Sun");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.BigSun, "items/sun/BigSun");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.SmallSun, "items/sun/SmallSun");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.BlueSun, "items/sun/BlueSun");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.SmallBlueSun, "items/sun/SmallBlueSun");
		// Money drops. Unregistered ones fell back to the garden's lotus coin art, a different currency.
		GameAPP.coinPrefab.RegisterPath((int)ItemType.SilverCoin, "items/money/Silver");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.SmallSilverCoin, "items/money/Silver");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.GoldCoin, "items/money/Gold");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.SmallGoldCoin, "items/money/Gold");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.DiamondCoin, "items/money/Diamond");
	}

	private static void RegisterMusic()
	{
		GameAPP.musicPrefab.RegisterPath(0, "music/MainMenu");
		GameAPP.musicPrefab.RegisterPath(1, "music/SelectCard");
		GameAPP.musicPrefab.RegisterPath(2, "music/Day");
		GameAPP.musicPrefab.RegisterPath(3, "music/Day1");
		GameAPP.musicPrefab.RegisterPath(4, "music/Night");
		GameAPP.musicPrefab.RegisterPath(5, "music/Night1");
		GameAPP.musicPrefab.RegisterPath(6, "music/Pool");
		GameAPP.musicPrefab.RegisterPath(7, "music/Pool1");
		GameAPP.musicPrefab.RegisterPath(12, "music/loon");
		GameAPP.musicPrefab.RegisterPath(13, "music/battle");
		GameAPP.musicPrefab.RegisterPath(15, "music/IZE");
	}

	internal static bool EvictModeAssets()
	{
		// Visit every map even when an earlier map released assets.
		return GameAPP.audioPrefab.EvictModeAssets()
			| GameAPP.plantPrefab.EvictModeAssets()
			| GameAPP.prePlantPrefab.EvictModeAssets()
			| GameAPP.zombiePrefab.EvictModeAssets()
			| GameAPP.preZombiePrefab.EvictModeAssets()
			| GameAPP.bulletPrefab.EvictModeAssets()
			| GameAPP.particlePrefab.EvictModeAssets()
			| GameAPP.coinPrefab.EvictModeAssets()
			| GameAPP.gridItemPrefab.EvictModeAssets()
			| GameAPP.spritePrefab.EvictModeAssets()
			| GameAPP.musicPrefab.EvictModeAssets()
			| Port41M10Resources.Evict();
	}
}
