using System.Collections.Generic;

namespace CupheadUnlockFPS
{
    /// Where each drawing of a stage is continued, measured offline from the art of the game.
    /// Names are paths in the scene. The numbers are the left and right mirror lines, in units of the drawing itself:
    /// past the original picture, where the drawing is still whole and the join shows the least.
    public static partial class Wide
    {
        private const float None = float.NaN;

        private class Layer
        {
            public string path;
            public float left, right;
            public bool stretch;
        }

        private static Layer Mirror(string path, float left, float right)
        {
            return new Layer { path = path, left = left, right = right };
        }

        /// For shades that darken the edges: their last column continues, instead of a reflection.
        private static Layer Stretch(string path, float left, float right)
        {
            return new Layer { path = path, left = left, right = right, stretch = true };
        }

        // Scenes listed here are filled layer by layer. An empty list means that the scenery scrolls or is wide enough.
        private static readonly Dictionary<string, Layer[]> layered = new Dictionary<string, Layer[]>
        {
            { "scene_level_tutorial", new[]
            {
                Mirror("Level/LevelCamera/Background/Back", -632f, 632f),
                Stretch("Level/LevelCamera/Background/Fader", -634f, 634f),
                Mirror("Level/LevelCamera/Background/Front", -632f, 632f),
            } },
            { "scene_level_pirate", new[]
            {
                Mirror("Level/Water/D", -640f, 640f),
                Mirror("Level/Water/C", -640f, 640f),
                Mirror("Level/Water/B", -640f, 640f),
                Mirror("Level/Dock/Back", 8f, None),
                Mirror("Level/Dock/Front", 117.9f, None),
                Mirror("Level/Water/A", -640f, 640f),
            } },
            { "scene_level_flower", new[]
            {
                Mirror("Level/Sky_sea/flower_bg_sky", -699f, 707f),
                Mirror("Level/Sky_sea/flower_bg_water_twinkle (1)", -533.5f, None),
                Mirror("Level/Background/flower_bg_hills", -679f, 695f),
                Mirror("Level/Background/flower_bg_main", -694f, 704f),
                Mirror("Level/Foreground/flower_bg_fg-bush", None, 205.5f),
                Mirror("Level/Foreground/flower_bg_fg", -711f, 732f),
            } },
            { "scene_level_train", new[]
            {
                Mirror("Background/train_bg_0013", -698.5f, 706.5f),
            } },
            { "scene_level_veggies", new[]
            {
                Mirror("Background/veggie_bg_0012", -730.5f, 725f),
                Mirror("Background/veggie_bg_0011", -697.6f, 655.2f),
                Mirror("Background/veggie_bg_0010", -701.9f, 651.3f),
                Mirror("Background/veggie_bg_0009", -682f, 622f),
                Mirror("Background/veggie_bg_0008", -674.6f, 669.5f),
                Mirror("Background/veggie_bg_0007", -671.9f, 683.1f),
                Mirror("Background/veggie_bg_0006", -688f, 636f),
                Mirror("Background/veggie_bg_0005", -678f, 679.5f),
                Mirror("Background/veggie_bg_0004", -677.4f, 676.6f),
                Mirror("Midground/veggie_bg_0003", -681f, 664f),
                Mirror("Foreground/veggie_bg_0001", None, 674.2f),
            } },
            { "scene_level_frogs", new[]
            {
                Mirror("Background/Booths", -843f, 827f),
                Mirror("Background/Stage", -810.7f, 822.9f),
                Mirror("Background/Hall", -810.9f, 835.2f),
                Mirror("Foreground/Tables", -757.1f, 785.1f),
                Mirror("Foreground/Plants", -868.1f, 741.7f),
            } },
            { "scene_level_bee", new[]
            {
                Mirror("Background/Middle/3/bee_background_hive_center_d", None, 488.9f),
                Mirror("Background/Middle/1/bee_background_hive_center_b", None, 349.5f),
                Mirror("Background/Middle/0/bee_background_hive_center_a", None, 306f),
                Mirror("Background/Hive/2/2B/Back", -799f, 799f),
                Mirror("Background/Hive/1/1C/Back", -799f, 799f),
                Mirror("Background/Hive/1/1B/Back", -799f, 799f),
                Mirror("Background/Hive/4/4B/Back", -799f, 799f),
                Mirror("Background/Hive/3/3B/Back", -799f, 799f),
                Mirror("Background/Hive/4/4A/Back", -799f, 799f),
                Mirror("Background/Hive/2/2A/Back", -799f, 799f),
                Mirror("Background/Hive/1/1A/Back", -799f, 799f),
                Mirror("Background/Hive/3/3A/Back", -799f, 799f),
                Mirror("Background/Hive/4/4A/Front", -790f, 758f),
                Mirror("Background/Hive/2/2B/Front", -756f, 764f),
                Mirror("Background/Hive/4/4B/Front", -792f, 766f),
                Mirror("Background/Hive/2/2A/Front", -756f, 770f),
                Mirror("Background/Hive/1/1C/Front", -792f, 768f),
                Mirror("Background/Hive/3/3B/Front", -792f, 766f),
                Mirror("Background/Hive/3/3A/Front", -756f, 756f),
                Mirror("Background/Hive/1/1A/Front", -758f, 766f),
                Mirror("Background/Hive/1/1B/Front", -756f, 766f),
                Mirror("Honey/Waterfalls/Left/bee_bg_honeyfalls_a_0001", None, -1f),
                Mirror("Honey/Waterfalls/Right/bee_bg_honeyfalls_a_0001", None, -1f),
                Mirror("Honey/Bottom/sprite_honey_bottom_b", -726.2f, 730.2f),
                Mirror("Honey/Bottom/sprite_honey_bottom_a", -726.2f, 730.2f),
            } },
            { "scene_level_mouse", new[]
            {
                Mirror("Background/mouse_bg_background", -674f, 602f),
                Mirror("Background/mouse_bg_wall", -672f, 672f),
                Mirror("Background/mouse_bg_wall/mouse_bg_phase_1_wall_Front", -673.5f, 669.5f),
                Mirror("AlternateForeground/mouse_bg_foreground_b2", -678f, 692f),
                Mirror("Foreground/mouse_bg_foreground_b2", -678f, 692f),
                Mirror("Foreground/mouse_bg_foreground_b1", -692f, 686f),
                Mirror("AlternateForeground/mouse_bg_foreground_b1", -692f, 686f),
                Mirror("Foreground/mouse_bg_foreground_a", -688f, 699f),
                Mirror("AlternateForeground/mouse_bg_foreground_a", -690f, 699f),
            } },
            { "scene_level_dragon", new[]
            {
                Mirror("Rain/RainBackgroundWhite", -679f, 684f),
                Mirror("Rain/RainForegroundFarWhite", -689f, 675f),
                Mirror("Rain/RainForegroundFarWhite/RainForegroundFarBlack", -649f, 659f),
                Mirror("Rain/RainForegroundNear", -665f, 684f),
            } },
            { "scene_level_flying_bird", new Layer[0] },
            { "scene_level_flying_mermaid", new[]
            {
                Mirror("Background/SkyLayer/mermaid_bg_sky_0001", -835f, 837f),
            } },
            { "scene_level_flying_blimp", new Layer[0] },
            { "scene_level_slime", new[]
            {
                Mirror("LevelArt/BG/slime_bg_bg_far_forest", -705.5f, 665.5f),
                Mirror("LevelArt/BG/slime_bg_bg_evergreens", -666f, 697f),
                Mirror("LevelArt/BG/slime_bg_bg_forest", -709f, 669f),
                Mirror("LevelArt/MG/slime_bg_mg_main_ground", -693f, 687f),
                Mirror("LevelArt/FG/slime_bg_fg_mushrooms_left", -275.5f, None),
                Mirror("LevelArt/FG/slime_bg_fg_mushrooms_right", None, 424f),
            } },
            { "scene_level_baroness", new Layer[0] },
            { "scene_level_robot", new[]
            {
                Mirror("Level/Backgrounds/robot_bg_sky", -710f, 710f),
            } },
            { "scene_level_clown", new[]
            {
                Mirror("Background/Sky_L1", -742f, 748f),
                Mirror("Background/Main_L4", -730f, 685f),
                Mirror("Background/clown_bg_cloud_0003", -194f, None),
                Mirror("Background/Left_Slide_L15", -70.5f, None),
                Mirror("Background/Mid_Coaster_L16", None, 721f),
                Mirror("Background/Mid_Coaster", None, 722f),
                Mirror("Background/Close_Coaster_L20", None, 91f),
                Mirror("Middle/Track_L0", -748f, 695f),
                Mirror("Middle/Track_L2", -732f, 701f),
                Mirror("Foreground/Back_Shadow_L0", -755f, 755f),
                Mirror("Foreground/Left_Sign_L2", -198f, None),
                Mirror("Foreground/Right_Sign_L2", None, 217.5f),
            } },
            { "scene_level_sally_stage_play", new[]
            {
                Mirror("Backgrounds/Main/Floor/3_sally_bg_fg_far_floor", -743f, 711f),
                Mirror("Backgrounds/Background_Church/18_sally_bg_church_sky", -535.5f, None),
                Mirror("Backgrounds/Background_House/5_sally_bg_house_sky_trees", -740f, 740f),
                Mirror("Backgrounds/Background_Nunnery/8_sally_bg_nunnery_sky", -740f, 740f),
                Mirror("Backgrounds/Background_Finale/21_sally_bg_finale_sky", None, 593f),
                Mirror("Backgrounds/Main/Floor/2_sally_bg_fg_mid_floor", -751f, 739f),
                Mirror("Backgrounds/Background_Nunnery/7_sally_bg_nunnery_tree_statue", None, 655.5f),
                Mirror("Backgrounds/Main/Floor/0_sally_bg_fg_near_floor", -741f, 741f),
                Mirror("Backgrounds/Background_House/2_sally_bg_church_car_fence_bushes", -724.5f, 718.5f),
                Mirror("Backgrounds/Background_Purgatory/25_sally_bg_purgatory_back_clouds", None, 665.5f),
                Mirror("Backgrounds/Background_Finale/15_sally_bg_finale_right_clouds", None, 232f),
                Mirror("Backgrounds/Background_Nunnery/2_sally_bg_nunnery_bushes", None, 660f),
                Mirror("Backgrounds/Background_Church/11_sally_bg_church_backdrop", -579.5f, 579.5f),
                Mirror("Backgrounds/Background_Nunnery/1_sally_bg_nunnery_light_rays_02", -770f, 777f),
                Mirror("Backgrounds/Background_Purgatory/20_sally_bg_purgatory_mid_clouds", -667.5f, 627.5f),
                Mirror("Backgrounds/Background_Finale/11_sally_bg_finale_mask_for_pale_pink_lights_02", None, 724f),
                Mirror("Backgrounds/Background_Church/7_sally_bg_church_side_curtains", -773.5f, 773.5f),
                Mirror("Backgrounds/Background_Purgatory/18_sally_bg_purgatory_mask_for_mid_light_rays_02", -768f, None),
                Mirror("Backgrounds/Background_Purgatory/18_sally_bg_purgatory_mask_for_mid_light_rays_02/18_sally_bg_purgatory_mask_for_mid_light_rays_02_CLEAR", -768f, None),
                Mirror("Backgrounds/Background_Purgatory/17_sally_bg_purgatory_mid_light_rays_02_MASK_IT", -87f, None),
                Mirror("Backgrounds/Background_Purgatory/20_sally_bg_purgatory_mid_clouds/20_sally_bg_purgatory_mid_clouds (2)", -667.5f, 627.5f),
                Mirror("Backgrounds/Background_Purgatory/16_sally_bg_purgatory_mask_for_mid_light_rays_01", -768f, None),
                Mirror("Backgrounds/Background_Church/5_sally_bg_church_pews", -700f, 700f),
                Mirror("Backgrounds/Background_Purgatory/15_sally_bg_purgatory_mid_light_rays_01_MASK_IT", -110.5f, None),
                Mirror("Backgrounds/Background_Purgatory/16_sally_bg_purgatory_mask_for_mid_light_rays_01/16_sally_bg_purgatory_mask_for_mid_light_rays_01_CLEAR", -768f, None),
                Mirror("Backgrounds/Background_Finale/7_sally_bg_finale_banner", -577f, 577f),
                Mirror("Backgrounds/Background_Finale/5_sally_bg_finale_fence", -165.5f, None),
                Mirror("Backgrounds/Background_Church/1_sally_bg_church_banner", -577.5f, 577.5f),
                Mirror("Backgrounds/Background_Finale/3_sally_bg_finale_mask_for_pale_pink_lights_01", None, 724f),
                Mirror("Backgrounds/Background_Purgatory/20_sally_bg_purgatory_mid_clouds/20_sally_bg_purgatory_mid_clouds (3)", -667.5f, 627.5f),
                Mirror("Backgrounds/Background_Finale/1_sally_bg_finale_mask_for_pale_yellow_lights", -773f, 715f),
                Mirror("Backgrounds/Background_Purgatory/7_sally_bg_purgatory_fg_clouds/7_sally_bg_purgatory_fg_clouds (1)", None, 684.5f),
                Mirror("Backgrounds/Background_Purgatory/7_sally_bg_purgatory_fg_clouds", None, 684.5f),
                Mirror("Backgrounds/Background_Purgatory/7_sally_bg_purgatory_fg_clouds/7_sally_bg_purgatory_fg_clouds_CLEAR", None, 684.5f),
                Mirror("Backgrounds/Main/Main Stage/1_sally_bg_stage_side_curtains_shadows_muliply", -780f, 780f),
                Mirror("Backgrounds/Curtain/1_sally_bg_stage_asbestos_shadow", -769f, 760f),
                Mirror("Backgrounds/Curtain/0_sally_bg_stage_asbestos_curtain", -689f, 723f),
                Mirror("Backgrounds/Main/Main Stage/0_sally_bg_stage-side_curtains", -737f, 729f),
                Mirror("Backgrounds/Main/Main Stage/8_sally_bg_stage_lights_overlay", -780f, 724f),
                Mirror("Backgrounds/Main/Main Stage/7_sally_bg_stage_lights_shine", -697f, 743f),
                Mirror("Backgrounds/Main/Main Stage/4_sally_bg_stage_lights_topper", -739f, 743f),
                Mirror("Backgrounds/Main/Main Stage/1_sally_bg_stage_fg_ropes", -670f, 515f),
                Stretch("Level/LevelCamera/0_sally_bg_vignette", -775f, 775f),
            } },
            { "scene_level_dice_palace_domino", new[]
            {
                Mirror("Level/Background/WhiteBackground", -698f, 698f),
                Mirror("Level/Background/Floor/Undercarriage", -964f, 954f),
                Mirror("Level/MidGround/WallShadow", -403f, None),
                Mirror("Level/Background/Floor/FloorShadow", None, 419.5f),
                Mirror("Level/MidGround/Hydraulic/HydraulicBack_1", -24f, None),
                Mirror("Level/MidGround/Hydraulic/HydraulicTube_1", -260f, None),
                Mirror("Level/MidGround/Hydraulic/HydraluicTube_2", -258.5f, None),
                Mirror("Level/MidGround/Hydraulic/HydraulicTop_2", -56f, None),
                Mirror("Level/Foreground/Domino3", None, 46.5f),
                Stretch("Level/Foreground/Vignette", -692f, 692f),
            } },
            { "scene_level_dice_palace_chips", new[]
            {
                Mirror("Level/Background/poker_bg_far", -623.5f, 685.5f),
                Mirror("Level/Background/poker_bg_main", -709f, 675f),
                Mirror("Level/Background/SmokeTop", -659f, 659f),
                Mirror("Level/Background/poker_fg_arm", None, 280.5f),
                Mirror("Level/Background/poker_fg_hands", -175f, None),
            } },
            { "scene_level_dice_palace_cigar", new[]
            {
                Mirror("Level/Background/SmokeBottom", -663.5f, 675.5f),
                Mirror("Level/Background/SmokeTopRight", None, 252.5f),
                Mirror("Level/Background/FireFG", -661f, 670f),
                Mirror("Level/SmokeTop", -659f, 659f),
            } },
            { "scene_level_dice_palace_booze", new[]
            {
                Mirror("BackgroundHandler/Backdrop", -673f, 681f),
                Mirror("BackgroundHandler/Plants/LeftPlant", -113f, None),
                Mirror("BackgroundHandler/TableOne/Table1", -306.5f, None),
                Mirror("BackgroundHandler/TableOne/SpotlightTable1", -312.5f, None),
                Mirror("BackgroundHandler/TableOne/FurStoleWoman", -276f, None),
                Mirror("BackgroundHandler/Ground", -654.5f, 690.5f),
                Mirror("BackgroundHandler/Foreground", -692f, 704f),
            } },
            { "scene_level_dice_palace_roulette", new[]
            {
                Mirror("Background/roulette_bg_background", -732.5f, 739.5f),
                Mirror("Background/roulette_bg_main_ground", -717.8f, 683.2f),
                Mirror("Background/roulette_bg_curtains", -694.5f, 692.5f),
                Mirror("Foreground/roulette_fg_strip_b", None, 210f),
            } },
            { "scene_level_dice_palace_rabbit", new[]
            {
                Mirror("Level/Background/Background_0", -705.5f, 669.5f),
                Mirror("Level/Background/Fog_1", None, 771f),
                Mirror("Level/Background/Cards_3", -629.5f, None),
                Mirror("Level/Background/Roses_4", -712.5f, 712.5f),
                Mirror("Level/Ground", -709f, 703f),
                Mirror("Level/Background/Banners_5", -727.5f, 713.5f),
                Mirror("Level/Background/Yellow_Spotlight_6", None, 587.5f),
                Mirror("Level/Background/Blue_Spotlight_7", -593.5f, None),
                Mirror("Level/Foreground/Flowers_1", None, 249.5f),
                Mirror("Level/Foreground/Fog_2", -511.5f, None),
            } },
            { "scene_level_flying_genie", new[]
            {
                Mirror("Level/Background", -647.5f, 647.5f),
                Stretch("Level/Background/BG_Gradient", -733.5f, 733.5f),
            } },
            { "scene_level_dice_palace_flying_horse", new[]
            {
                Stretch("Level/Foreground/kd_horse_bg_vignette", -799.5f, 799.5f),
            } },
            { "scene_level_dice_palace_flying_memory", new[]
            {
                Mirror("Level/Background/Background", -667.5f, 675.5f),
                Mirror("Level/Background/Box", -672f, 682f),
                Mirror("Level/Background/CardFrame", -745f, 729f),
                Mirror("Level/Background/BackPlush", -720f, 720f),
                Mirror("Level/Background/MidPlush", -721.5f, 723.5f),
                Mirror("Level/Background/ForegroundPlush", -692f, 702f),
            } },
            { "scene_level_dice_palace_eight_ball", new[]
            {
                Mirror("Level/Background/scaler_bg_background/8ball_bg_background", -664.5f, 650.5f),
                Mirror("Level/Background/8ball_bg_ball_orange-solid", -65f, None),
                Mirror("Level/Background/8ball_main", -686.5f, 670.5f),
                Mirror("Level/Foreground/8ball_fg_cue_green", -542f, None),
            } },
            { "scene_level_dice_palace_main", new[]
            {
                Mirror("Level/Background/kd_bg_painting", -678.5f, 658.5f),
                Mirror("Level/Background/kd_bg_table", -707.5f, 709.5f),
                Stretch("Level/Foreground/kd_vignette", -840.5f, 840.5f),
            } },
            { "scene_level_devil", new[]
            {
                Mirror("Phase1/Phase1/Phase1Background/far/devil_bg_volcanos (1)", -714f, 712f),
                Mirror("Phase1/Phase1/Phase1Background/far/devil_bg_volcanos", -714f, 712f),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition", -706.1f, 690.1f),
                Mirror("Phase1/Phase1/Phase1Background/devil_bg_ph_1_pillars", -714f, 714f),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition/devil_bg_trans_money_pile_1", None, 192.5f),
                Mirror("Phase1/Phase1/Phase1Background/devil_bg_ph_1_pillars_top", -722f, 722f),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition/devil_bg_trans_money_pile_2", -183f, None),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition/devil_bg_trans_rock_1", -123f, None),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition/devil_bg_trans_rock_2", None, 222.5f),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition/devil_bg_trans_black_fade", -1060f, 1060f),
                Mirror("Phase2Background/devil_ph2+3_bg_devil_ph2+3_bg_far_back", -688f, 686f),
                Mirror("Phase1/Phase1/Phase1Background/devil_bg_ph_1_foreground", -1039.5f, 1033.5f),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition/devil_bg_ph_1_top_hider", -863f, 856f),
                Mirror("Phase1/Phase1/Phase1Background/Phase1Transition/devil_bg_trans_rock_shelf", -671.5f, 683.5f),
            } },
            { "scene_level_mausoleum", new[]
            {
                Mirror("Background/Background_WORLD3", -832f, 838f),
                Mirror("Background/Background_WORLD2", -834f, 839f),
                Mirror("Background/Background_WORLD1", -832f, 838f),
                Mirror("Background/mausoleum_mg_window_glow", None, 317.5f),
                Mirror("Background/Background_WORLD3/mausoleum_fg_w3", -829f, 880f),
                Mirror("Background/Background_WORLD1/mausoleum_fg_w1", -806f, 795f),
                Mirror("Background/Background_WORLD2/mausoleum_fg_w2", -790f, 801f),
            } },
            { "scene_level_flying_cowboy", new Layer[0] },
            { "scene_level_airplane", new[]
            {
                Mirror("Level/BG/Sky", -853.9f, 853.9f),
                Mirror("Level/BG/Hills", -771.3f, 863.5f),
            } },
            { "scene_level_rum_runners", new[]
            {
                Mirror("Level/BG/back_cave_wall_0", -1006f, 1006f),
                Mirror("Level/BG/far_city2_2", -824f, None),
                Mirror("Level/BG/far_city1_3", -847f, None),
                Mirror("Level/BG/mounds_5", -838f, None),
                Mirror("Level/BG/main_city_8", None, 797f),
                Mirror("Level/BG/cave_frame_11", -907f, 879f),
                Mirror("Level/BG/jail_12", -897f, None),
                Mirror("Level/BG/mine_track_13", -900f, None),
                Mirror("Level/MG/lower_right_rock_0", None, 893f),
                Mirror("Level/MG/mid_right_rock_4", None, 901f),
                Mirror("Level/MG/top_left_rock_8", -911f, None),
                Mirror("Level/MG/mid_left_rock_9", -924f, None),
                Mirror("Level/MG/lower_left_rock_11", -927f, None),
                Mirror("Level/MG/top_right_rock_12", None, 898f),
                Mirror("Level/MG/low_bridge_13", -868f, 900f),
                Mirror("Level/MG/lower_front_vines_FG", -863f, 892f),
                Mirror("Level/FG/FG_right_bottles", None, 801f),
                Mirror("Level/FG/FG_left_crate", -868f, None),
                Mirror("Level/FG/FG_top_ropes", -821f, 818f),
            } },
            { "scene_level_old_man", new[]
            {
                Mirror("BG/Far/Sky_0", -1086f, 1088f),
                Mirror("BG/Far/Mountains_20", None, 987.5f),
                Mirror("BG/Far/Mountains_30", -1110f, 1116f),
                Mirror("BG/Far/Mountains_50", -1224.2f, 1236.2f),
                Mirror("BG/Far/CloudsLeft_75", -465f, None),
                Mirror("BG/Far/CloudsRight_75", None, 413f),
                Mirror("BG/Middle/Mountains_120", None, 634.5f),
                Mirror("BG/Middle/Mountains_130", -1059f, 1053f),
                Mirror("BG/Middle/Forest_140", -1099.7f, 1075.7f),
                Mirror("Stomach/Background", -953.5f, 912.5f),
                Mirror("Stomach/Liquid", -920.5f, 915.5f),
                Mirror("Stomach/Midground/Behind", -827.5f, 828.5f),
                Mirror("Stomach/Midground/InFront", -800.5f, None),
                Mirror("Stomach/Foreground/Top", -881f, 895f),
            } },
            { "scene_level_snow_cult", new[]
            {
                Mirror("Level/BG/0Sky", -656f, 688f),
                Mirror("Level/BG/2Clouds", -677.5f, 669.5f),
                Mirror("Level/BG/3Icebergs", -670.5f, 672.5f),
                Mirror("Level/BG/7Castle", -683.5f, 774.5f),
                Mirror("Level/BG/10FrontWalls", -732.5f, 774.5f),
                Mirror("Level/BG/20LakeLowerPart", -677.5f, 671.5f),
                Mirror("Level/BG/20LakeLowerPart/LowerSkyMountains", -592.3f, 762.7f),
                Mirror("Level/BG/30Main", -706.5f, 718.5f),
                Mirror("Level/BG/SnowCultists/CultistsB", -705.5f, 713.5f),
                Mirror("Level/BG/30Main/BackSeats", -735.5f, 742.5f),
                Mirror("Level/BG/SnowCultists/CultistsA", -724.5f, 717.5f),
                Mirror("Level/BG/30Main/FrontLayer", -734.5f, 738.5f),
                Mirror("Level/BG/snowbeast_mask", -28.5f, 28.5f),
                Mirror("Level/BG/snowbeast_mask/snowbeast_mask (1)", -28.5f, 28.5f),
                Mirror("YetiSpawnPos", None, 209.7f),
                Mirror("Level/BG/0CandlesWAX", -698f, None),
            } },
            { "scene_level_saltbaker", new[]
            {
                Mirror("BackgroundPhase3/SkyBack", -794.7f, 794.7f),
                Mirror("BackgroundPhase3/SkyBack/SkyFront", -801.7f, 801.7f),
                Mirror("BackgroundPhase1and2/Middle/10-sb_ph1_ph2_bg_main_transition_area_mid", -854.5f, 854.5f),
                Mirror("BackgroundPhase1and2/FarBack/13-sb_ph1_ph2_bg_upper_main", -854.5f, 848.5f),
                Mirror("BackgroundPhase1and2/Middle/11-sb_ph1_ph2_bg_main_transition_area_low", -854.5f, 852.5f),
                Mirror("BackgroundPhase1and2/FarBack/12-sb_ph1_ph2_bg_upper_shadow", -833.5f, 833.5f),
                Mirror("BackgroundPhase1and2/KitchenMain", -854.5f, 854.5f),
                Mirror("BackgroundPhase1and2/Middle/09-sb_ph1_ph2_bg_main_transition_area_high", -844.5f, 854.5f),
                Mirror("BackgroundPhase1and2/MidSideTables", -854.5f, 854.5f),
                Mirror("BackgroundPhase1and2/FarBack/06-sb_ph1_ph2_bg_broken_upper_floor", -854.5f, 854.5f),
                Mirror("BackgroundPhase3/far-dunes", -821.5f, 819.5f),
                Mirror("BackgroundPhase3/mid/mid-dunes-front", -824f, 824.6f),
                Mirror("BackgroundPhase3/main-bg/main-pit", -796.8f, 814.8f),
                Mirror("BackgroundPhase3/main-bg", -817f, 815f),
                Mirror("BackgroundPhase3/main-bg/main-ground", -815.1f, 819.1f),
                Mirror("BackgroundPhase3/main-bg/main_ground_light_rim", -815.7f, 814.5f),
                Mirror("BackgroundPhase1and2/03-sb_ph1_ph2_fg_objects_left", -95.3f, None),
                Mirror("BackgroundPhase1and2/03-sb_ph1_ph2_fg_objects_right", None, 180.9f),
                Mirror("BackgroundPhase3/FGSaltRight/FGSaltRightSprite", None, 312.6f),
                Mirror("BackgroundPhase3/FGSaltLeft/FGSaltLeftSprite", -306.6f, None),
            } },
            { "scene_level_chalice_tutorial", new[]
            {
                Mirror("Background", -937.8f, 954.7f),
            } },
            { "scene_level_graveyard", new[]
            {
                Mirror("AstralPlaneSpinner/Space", -683.5f, 683.5f),
                Mirror("AstralPlaneSpinner/StarsA", -683.5f, 683.5f),
                Mirror("AstralPlaneSpinner/StarsB", -683.5f, 683.5f),
                Mirror("Background/devil_ph2+3_bg_small_whisps_merged_loop_parallax/devil_ph2+3_bg_small_whisps_merged_loop", -700f, 703f),
                Mirror("Background/devil_ph2+3_bg_smoke_loop----screen_mode_parallax/devil_ph2+3_bg_smoke_loop----screen_mode", -679.5f, 679.5f),
            } },
            { "scene_level_chess_knight", new[]
            {
                Mirror("Level/BG/Outside", -683.5f, 681.5f),
                Mirror("Level/BG/WindowGlares", -708.5f, 701.5f),
                Mirror("Level/BG/Main", -677f, 677f),
            } },
            { "scene_level_chess_pawn", new[]
            {
                Mirror("BG/Main", -797.4f, 789.4f),
                Mirror("BG/MainTopper", -801.4f, 803.4f),
            } },
            { "scene_level_chess_queen", new[]
            {
                Mirror("Level/BG/FarWalls", -819.1f, 817.1f),
                Mirror("Level/BG/FarPile", -955.2f, 955.2f),
                Mirror("Level/BG/NearPile", -828.5f, 804.5f),
                Mirror("Level/BG/BackRoom", -823.5f, 791.5f),
                Mirror("Level/BG/Main", -836.9f, 860.9f),
                Mirror("Level/BG/Foreground", -852.7f, 792.7f),
            } },
            { "scene_level_chess_rook", new[]
            {
                Mirror("BG/BackCellLeft", -834.8f, None),
                Mirror("BG/Main", -843.6f, 823.4f),
                Mirror("BG/Foreground", -893.4f, 880.4f),
            } },
            { "scene_level_chess_bishop", new[]
            {
                Mirror("BG/BackFurther", -810.3f, 807.9f),
                Mirror("BG/Main", -840.8f, 843.3f),
                Mirror("BG/MainTop", -838.4f, 842.8f),
                Mirror("BG/Foreground", -842.5f, 808.5f),
                Mirror("BG/ForegroundRight", None, 52.7f),
                Mirror("BG/ForegroundLeft", -312.3f, None),
            } },
            { "scene_level_chess_castle", new[]
            {
                Mirror("Sky", -833.5f, 833.5f),
                Mirror("Castle", -874.1f, 784.7f),
                Mirror("Platform", -1082.1f, 1075.2f),
            } },
        };
    }
}
