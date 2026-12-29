using System.Collections.Generic;

namespace CupheadUnlockFPS
{
    /// Bosses drawn only up to the edge of the original picture, measured offline from the art of the game.
    public static partial class Wide
    {
        private class Cut
        {
            /// How the names of the frames start.
            public readonly string start;
            /// Where the drawing is still whole, in units of the drawing itself, and the side that it is cut on.
            public readonly float line;
            public readonly int side;
            /// Endings of the frames where only a tip crosses the line, which is really the end of the drawing.
            public readonly string[] skip;
            /// The drawing is reflected at the line instead of drawn out.
            public bool mirror;

            public Cut(string start, float line, int side, params string[] skip)
            {
                this.start = start;
                this.line = line;
                this.side = side;
                this.skip = skip;
            }
        }

        private static Cut Reflect(string start, float line, int side, params string[] skip)
        {
            return new Cut(start, line, side, skip) { mirror = true };
        }

        private static readonly Dictionary<string, Cut[]> cuts = new Dictionary<string, Cut[]>
        {
            { "scene_level_pirate", new[]
            {
                new Cut("pirate_boat_transition_", 520f, 1, "0002"),
                new Cut("pirate_whaleboat_beam_charge_", 535f, 1),
                new Cut("pirate_whaleboat_death_", 535f, 1),
                new Cut("pirate_whaleboat_idle_", 535f, 1),
                new Cut("pirate_boat_idle_", 330f, 1),
                new Cut("pirate_boat_blink_", 330f, 1),
                new Cut("pirate_boat_cannon_", 330f, 1),
                new Cut("pirate_boat_wince_", 330f, 1),
                new Cut("pirate_boatRail_", 50f, 1),
                // The ink that covers the screen.
                Reflect("pirate_squid_ink_screen_", 649.5f, 1),
                Reflect("pirate_squid_ink_screen_", -649.5f, -1),
                new Cut("pirateShark_entry_", -417.5f, -1),
                new Cut("pirateShark_bite_", -417.5f, -1),
                new Cut("pirateShark_trans_", -417.5f, -1),
                new Cut("pirateShark_leave_", -417.5f, -1),
                new Cut("pirateShark_Leave_", -417.5f, -1),
                new Cut("pirateShark_leaveB_", -345f, -1),
            } },
            { "scene_level_veggies", new[]
            {
                new Cut("veggie_onion_tears_intro_", 640.5f, 1),
                new Cut("veggie_onion_tears_loop_", 640.5f, 1),
                new Cut("veggie_onion_tears_outro_", 640.5f, 1),
            } },
            { "scene_level_mouse", new[]
            {
                new Cut("cat_paw_initial_", -458.5f, -1),
                new Cut("cat_paw_main_", -464.5f, -1),
                new Cut("cat_paw_hit_", -462.5f, -1),
                new Cut("cat_paw_outro_", -424.5f, -1),
            } },
            { "scene_level_baroness", new[]
            {
                // Behind the castle: its back wall goes on, and the edge of one more tower stands in front of it.
                new Cut("baroness_chase_missing_wall_fix", 497f, 1),
                new Cut("castle_chase_wall_", 515f, 1),
                Reflect("baroness_castle_idle_", 505f, 1),
                Reflect("baroness_castle_idle_top_", 505f, 1),
                Reflect("baroness_castle_eyes_loop_", 505f, 1),
                Reflect("baroness_castle_eyes_loop_top_", 505f, 1),
                Reflect("baroness_castle_open_", 505f, 1),
                Reflect("baroness_castle_open_loop_", 505f, 1),
                Reflect("baroness_castle_open_loop_top_", 505f, 1),
                Reflect("baroness_castle_open_loop_bottom_", 505f, 1),
                Reflect("baroness_castle_phase2_", 505f, 1),
                Reflect("baroness_castle_easy_death_", 505f, 1),
                Reflect("castle_chase_a_", 505f, 1),
                Reflect("castle_chase_b_", 505f, 1),
                Reflect("castle_chase_c_", 505f, 1),
                Reflect("castle_death_", 505f, 1),
            } },
            { "scene_level_dice_palace_chips", new[]
            {
                new Cut("chipstack_intro_final_", 415f, 1, "0052", "0017", "0035"),
            } },
            { "scene_level_dice_palace_rabbit", new[]
            {
                new Cut("kingdice_rabbit_intro_handsolo_", 455f, 1),
            } },
            { "scene_level_flying_genie", new[]
            {
                new Cut("genie_ph3_death_", 316f, 1),
                new Cut("genie_ph3_face_attack_", 316f, 1),
                new Cut("genie_ph3_idle_", 316f, 1),
                new Cut("genie_ph3_intro_", 316f, 1),
            } },
            { "scene_cutscene_kingdice", new[]
            {
                new Cut("king_dice_cinema_A_words_C", -726f, -1),
                new Cut("king_dice_cinema_A_words_C", 724f, 1),
                new Cut("king_dice_cinema_bottom_bar", -726f, -1),
                new Cut("king_dice_cinema_bottom_bar", 724f, 1),
                new Cut("king_dice_cinema_top_bar", -726f, -1),
                new Cut("king_dice_cinema_top_bar", 724f, 1),
                new Cut("king_dice_cinema_B_words_A", -726f, -1),
                new Cut("king_dice_cinema_B_words_A", 724f, 1),
                new Cut("king_dice_cinema_B_words_B", -726f, -1),
                new Cut("king_dice_cinema_B_words_B", 724f, 1),
                new Cut("king_dice_cinema_A_words_A", -726f, -1),
                new Cut("king_dice_cinema_A_words_A", 724f, 1),
                new Cut("king_dice_cinema_A_words_B", -726f, -1),
                new Cut("king_dice_cinema_A_words_B", 724f, 1),
            } },
            { "scene_cutscene_intro", new[]
            {
                new Cut("img_sprite_white", -63.9f, -1),
                new Cut("img_sprite_white", 63.9f, 1),
            } },
            { "scene_cutscene_devil", new[]
            {
                new Cut("devil_cinema_bottom_bar", -720f, -1),
                new Cut("devil_cinema_bottom_bar", 718f, 1),
                new Cut("cutscene_ending_bad_bg_black_bars(LORES)", -726f, -1),
                new Cut("cutscene_ending_bad_bg_black_bars(LORES)", 724f, 1),
                new Cut("devil_cinema_fight_transition", -726f, -1),
                new Cut("devil_cinema_fight_transition", 724f, 1),
                new Cut("devil_cinema_words_A", -726f, -1),
                new Cut("devil_cinema_words_A", 724f, 1),
                new Cut("devil_cinema_bad_ending_transition", -726f, -1),
                new Cut("devil_cinema_bad_ending_transition", 724f, 1),
                new Cut("devil_cinema_top_bar", -708f, -1),
                new Cut("devil_cinema_top_bar", 718f, 1),
                new Cut("devil_cinema_words_B", -726f, -1),
                new Cut("devil_cinema_words_B", 724f, 1),
                new Cut("img_sprite_white", -63.9f, -1),
                new Cut("img_sprite_white", 63.9f, 1),
            } },
            { "scene_cutscene_outro", new[]
            {
                new Cut("img_sprite_white", -63.9f, -1),
                new Cut("img_sprite_white", 63.9f, 1),
            } },
            { "scene_cutscene_world2", new[]
            {
                new Cut("W1_Defeat_Shot_5_Words_B", -726f, -1),
                new Cut("W1_Defeat_Shot_5_Words_B", 724f, 1),
                new Cut("W1_Defeat_Shot_2_Words", -726f, -1),
                new Cut("W1_Defeat_Shot_2_Words", 724f, 1),
                new Cut("W1_Defeat_Shot_4_Words", -726f, -1),
                new Cut("W1_Defeat_Shot_4_Words", 724f, 1),
                new Cut("w1_defeated_top_bar", -726f, -1),
                new Cut("w1_defeated_top_bar", 724f, 1),
                new Cut("W1_Defeat_Shot_1_Words", -726f, -1),
                new Cut("W1_Defeat_Shot_1_Words", 724f, 1),
                new Cut("W1_Defeat_Shot_3_Words", -726f, -1),
                new Cut("W1_Defeat_Shot_3_Words", 724f, 1),
                new Cut("w1_defeated_bottom_bar", -726f, -1),
                new Cut("w1_defeated_bottom_bar", 724f, 1),
                new Cut("W1_Defeat_Shot_5_Words_A", -726f, -1),
                new Cut("W1_Defeat_Shot_5_Words_A", 724f, 1),
            } },
            { "scene_cutscene_world3", new[]
            {
                new Cut("W2_Defeat_Shot_1_Words_A", -726f, -1),
                new Cut("W2_Defeat_Shot_1_Words_A", 724f, 1),
                new Cut("W2_Defeat_Shot_1_Words_B", -726f, -1),
                new Cut("W2_Defeat_Shot_1_Words_B", 724f, 1),
                new Cut("W2_Defeat_Bottom_Bar", -726f, -1),
                new Cut("W2_Defeat_Bottom_Bar", 724f, 1),
                new Cut("W2_Defeat_Top_Bar", -726f, -1),
                new Cut("W2_Defeat_Top_Bar", 724f, 1),
                new Cut("W2_Defeat_Shot_3_Words", -726f, -1),
                new Cut("W2_Defeat_Shot_3_Words", 724f, 1),
                new Cut("W2_Defeat_Shot_2_Words", -726f, -1),
                new Cut("W2_Defeat_Shot_2_Words", 724f, 1),
            } },
            { "scene_level_flying_cowboy", new[]
            {
                Reflect("cowgirl_cac_attack_breaks_loose_shadow_", -726f, -1),
                Reflect("cowgirl_cac_attack_high_cowgirl_breaks_loose_backer_", -726f, -1),
                new Cut("cowgirl_cac_attack_high_cowgirl_breaks_loose_backer_", 354f, 1, "0124", "0125", "0126"),
                new Cut("cowgirl_cac_attack_high_cowgirl_breaks_loose_backer_", 725f, 1),
                new Cut("cowgirl_cac_attack_high_cowgirl_breaks_loose_topper_", 354f, 1),
                new Cut("cowgirl_cac_attack_high_grab_rope_backer_", 354f, 1),
                new Cut("cowgirl_cac_attack_high_grab_rope_topper_", 354f, 1),
                new Cut("cowgirl_cac_attack_high_lasso_loop_backer_", 354f, 1),
                new Cut("cowgirl_cac_attack_high_lasso_loop_topper_", 354f, 1),
                Reflect("cowgirl_cac_attack_high_pull_stagger_backer_", -726f, -1),
                new Cut("cowgirl_cac_attack_high_pull_stagger_backer_", 725f, 1),
                Reflect("cowgirl_cac_attack_high_pull_stagger_topper_", -726f, -1),
                new Cut("cowgirl_cac_attack_high_pull_stagger_topper_", 354f, 1, "0092", "0093", "0094", "0095", "0096", "0097", "0098", "0099", "0100", "0101", "0102", "0103", "0104", "0105", "0106", "0107", "0108", "0109", "0110", "0111", "0112", "0113", "0114", "0115", "0116", "0117", "0118", "0119", "0120", "0121", "0122", "0123"),
                new Cut("cowgirl_cac_attack_high_pull_stagger_topper_", 725f, 1),
                Reflect("cowgirl_cac_attack_high_rope_toss_backer_", -726f, -1, "0072", "0073", "0074", "0075", "0076", "0077"),
                new Cut("cowgirl_cac_attack_high_rope_toss_backer_", -725f, -1, "0078", "0079", "0080"),
                new Cut("cowgirl_cac_attack_high_rope_toss_backer_", 354f, 1, "0070", "0071", "0072", "0073", "0074", "0075", "0076", "0077", "0078", "0079", "0080"),
                new Cut("cowgirl_cac_attack_high_rope_toss_backer_", 725f, 1),
                new Cut("cowgirl_cac_attack_high_rope_toss_topper_", 354f, 1),
                new Cut("cowgirl_cac_attack_low_grab_rope_", 428f, 1),
                new Cut("cowgirl_cac_attack_low_grab_rope_backer_", 354f, 1, "0021", "0022", "0023", "0024"),
                new Cut("cowgirl_cac_attack_low_grab_rope_backer_", 428f, 1),
                new Cut("cowgirl_cac_attack_low_grab_rope_topper_", 354f, 1, "0021", "0022", "0023", "0024", "0032", "0033", "0034", "0035", "0036", "0037", "0038", "0039", "0040"),
                new Cut("cowgirl_cac_attack_low_grab_rope_topper_", 428f, 1),
                new Cut("cowgirl_cac_attack_low_lasso_loop_", 428f, 1),
                new Cut("cowgirl_cac_attack_low_lasso_loop_topper_", 428f, 1),
                new Cut("cowgirl_cac_attack_low_pull_breaks_loose_backer_", 428f, 1),
                Reflect("cowgirl_cac_attack_low_pull_breaks_loose_topper_", -726f, -1),
                new Cut("cowgirl_cac_attack_low_pull_breaks_loose_topper_", 428f, 1, "0124", "0125", "0126", "0127", "0128"),
                new Cut("cowgirl_cac_attack_low_pull_breaks_loose_topper_", 725f, 1),
                Reflect("cowgirl_cac_attack_low_pull_stagger_", -726f, -1),
                new Cut("cowgirl_cac_attack_low_pull_stagger_", 725f, 1),
                Reflect("cowgirl_cac_attack_low_pull_stagger_topper_", -726f, -1),
                new Cut("cowgirl_cac_attack_low_pull_stagger_topper_", 428f, 1, "0088", "0089", "0090", "0091", "0092", "0093", "0094", "0095", "0096", "0097", "0098", "0099", "0100", "0101", "0102", "0103", "0104", "0105", "0106", "0107", "0108", "0109", "0110", "0111", "0112", "0113", "0114", "0115", "0116", "0117", "0118", "0119", "0120", "0121", "0122", "0123"),
                new Cut("cowgirl_cac_attack_low_pull_stagger_topper_", 725f, 1),
                Reflect("cowgirl_cac_attack_low_rope_toss_", -726f, -1, "0072", "0073", "0074", "0075", "0076", "0077"),
                new Cut("cowgirl_cac_attack_low_rope_toss_", -725f, -1, "0078", "0079", "0080"),
                new Cut("cowgirl_cac_attack_low_rope_toss_", 428f, 1, "0070", "0071", "0072", "0073", "0074", "0075", "0076", "0077", "0078", "0079", "0080"),
                new Cut("cowgirl_cac_attack_low_rope_toss_", 725f, 1),
                new Cut("cowgirl_cac_attack_low_rope_toss_topper_", 428f, 1),
                Reflect("cowgirl_cac_attack_pull_stagger_shadow_", -726f, -1),
                new Cut("cowgirl_cac_attack_pull_stagger_shadow_", 725f, 1),
                Reflect("cowgirl_cac_attack_rope_toss_shadow_", -726f, -1, "0072", "0073", "0074", "0075", "0076", "0077"),
                new Cut("cowgirl_cac_attack_rope_toss_shadow_", -725f, -1, "0078", "0079", "0080"),
                new Cut("cowgirl_cac_attack_rope_toss_shadow_", 725f, 1),
                new Cut("cowgirl_ph1_move_low_to_high_backer_", 337.5f, 1),
                new Cut("cowgirl_ph1_move_low_to_high_topper_", 337.5f, 1),
                new Cut("cowgirl_ph1_move_high_to_low_backer_low_", 360.5f, 1),
                new Cut("cowgirl_ph1_move_high_to_low_topper_low_", 342.5f, 1),
            } },
            { "scene_level_airplane", new[]
            {
                new Cut("ph2_dogcopter_eat_", 800f, 1, "0130", "0132", "0121", "0117", "0131", "0120", "0118"),
                new Cut("ph2_dogcopter_eat_topper_", 800f, 1),
                new Cut("ph3_dogcopter_rotate_camera_", 800f, 1),
                new Cut("ph3_dogcopter_rotate_camera_out_", 800f, 1, "0017"),
                new Cut("ph3_dogcopter_rotated_idle_", 800f, 1),
                new Cut("ph3_dogcopter_rotated_idle_jaw_", 800f, 1),
                new Cut("ph3_dogcopter_screen_grab_", 800f, 1),
                new Cut("ph3_dogcopter_screen_grab_a_", 800f, 1),
                new Cut("ph3_dogcopter_screen_grab_b_", 800f, 1, "0001", "0014", "0013"),
                new Cut("ph3_dogcopter_sideways_death_", 800f, 1),
                new Cut("ph3_dogcopter_sideways_death_jaw_", 800f, 1),
                new Cut("ph3_right_paw_", 800f, 1),
                new Cut("ph3_right_paw_merge_", 800f, 1),
                new Cut("ph3_dogcopter_rotate_camera_", -800f, -1, "0026", "0024"),
                new Cut("ph3_dogcopter_rotate_camera_out_", -800f, -1),
                new Cut("ph3_dogcopter_screen_grab_", -800f, -1, "0009", "0026", "0010"),
                new Cut("ph3_left_paw_", -800f, -1),
                new Cut("ph3_left_paw_merge_", -800f, -1),
                new Cut("ph1_dogcopter_intro_", 777.5f, 1),
            } },
            { "scene_level_rum_runners", new[]
            {
                new Cut("rumrunners_ph3_anteater_nose_", -800f, -1),
                new Cut("rumrunners_ph3_anteater_nose_down_", -800f, -1, "0039"),
                new Cut("rumrunners_ph3_anteater_nose_down_topper_", -800f, -1),
                new Cut("rumrunners_ph3_anteater_nose_up_", -800f, -1, "0039"),
                new Cut("rumrunners_ph3_anteater_nose_up_topper_", -800f, -1),
                new Cut("anteater_nose_attack_", -865f, -1),
                new Cut("anteater_nose_attack_neutral_", -865f, -1),
                new Cut("anteater_nose_attack_poke_a_", -865f, -1),
                new Cut("anteater_nose_attack_poke_a_alt_", -865f, -1),
                new Cut("anteater_nose_attack_poke_c_", -865f, -1),
            } },
            { "scene_level_old_man", new[]
            {
                new Cut("mountain_ph1_cauldron_attack_", 884f, 1),
                new Cut("mountain_ph1_cauldron_attack_alt_", 884f, 1),
                new Cut("mountain_ph1_idle_", 884f, 1),
                new Cut("mountain_ph1_idle_hand_", 884f, 1, "0031", "0008", "0009", "0011", "0030", "0012", "0032", "0010", "0013"),
                new Cut("omm_goose_attack_", 884f, 1),
                new Cut("omm_goose_attack_front_hand_", 884f, 1, "0066", "0055", "0056"),
                new Cut("omm_ph1_2_transition_body_", 884f, 1, "0080"),
                new Cut("omm_ph1_bear_attack_body_", 884f, 1),
                new Cut("omm_ph1_bear_attack_body_alt_", 884f, 1),
                new Cut("omm_ph1_bear_attack_left_hand_", 884f, 1, "0166", "0100"),
                new Cut("omm_ph1_intro_omm_face_", 884f, 1, "0048", "0033", "0027"),
                new Cut("omm_ph2_3_transition_", 465f, 1),
                new Cut("omm_ph2_3_transition_", -1215f, -1, "0144", "0149", "0152", "0151", "0141", "0154", "0140", "0143", "0153", "0148", "0150", "0147", "0146", "0142"),
                new Cut("omm_ph2_transition_left_hand_", -311.5f, -1),
                new Cut("omm_ph2_transition_left_hand_topper_", -311.5f, -1),
                new Cut("omm_ph2_transition_right_hand_", 313.5f, 1),
                new Cut("omm_ph2_transition_right_hand_topper_", 313.5f, 1),
            } },
            { "scene_cutscene_dlc_intro", new[]
            {
                new Cut("w1_defeated_top_bar", -726f, -1),
                new Cut("w1_defeated_top_bar", 724f, 1),
                new Cut("w1_defeated_bottom_bar", -726f, -1),
                new Cut("w1_defeated_bottom_bar", 724f, 1),
                Reflect("cutscene_intro_s4_mid_end", 1018f, 1),
            } },
            { "scene_cutscene_dlc_saltbaker_prebattle", new[]
            {
                new Cut("w1_defeated_top_bar", -726f, -1),
                new Cut("w1_defeated_top_bar", 724f, 1),
                new Cut("w1_defeated_bottom_bar", -726f, -1),
                new Cut("w1_defeated_bottom_bar", 724f, 1),
            } },
            { "scene_level_saltbaker", new[]
            {
                new Cut("saltbaker_ph02_hit_reaction_a_", 800f, 1),
                new Cut("saltbaker_ph02_hit_reaction_b_", 800f, 1),
                new Cut("saltbaker_ph02_hit_reaction_c_", 800f, 1),
                new Cut("saltbaker_ph02_hit_reaction_d_", 800f, 1),
                new Cut("saltbaker_ph02_idle_", 800f, 1),
                new Cut("saltbaker_ph02_intro_", 800f, 1),
                new Cut("saltbaker_ph02_mint_attack_a_", 800f, 1),
                new Cut("saltbaker_ph02_mint_attack_b_", 800f, 1),
                new Cut("saltbaker_ph2_foreground_hand_", 800f, 1),
                new Cut("saltbaker_ph02_hand_a_", -800f, -1, "0009", "0024", "0035", "0015", "0012", "0016", "0041", "0011", "0010", "0013", "0008", "0017", "0037", "0040", "0036", "0039", "0038", "0023", "0014"),
                new Cut("saltbaker_ph02_hand_b_", -800f, -1, "0008", "0022", "0028", "0012", "0026", "0010", "0019", "0005", "0036", "0009", "0021", "0006", "0035", "0018", "0015", "0023", "0013", "0020", "0024", "0045", "0014", "0004", "0011", "0025", "0016", "0017", "0007"),
                new Cut("saltbaker_ph2_foreground_hand_", -800f, -1),
                Reflect("sb_ph3_4_ground_break_", 825.5f, 1),
                Reflect("sb_ph3_4_ground_break_", -825.5f, -1),
                Reflect("sb_ph3_4_ground_break_topper_", 825.5f, 1),
                Reflect("sb_ph3_4_ground_break_topper_", -825.5f, -1),
            } },
            { "scene_cutscene_dlc_ending", new[]
            {
                new Cut("w1_defeated_top_bar", -726f, -1),
                new Cut("w1_defeated_top_bar", 724f, 1),
                new Cut("w1_defeated_bottom_bar", -726f, -1),
                new Cut("w1_defeated_bottom_bar", 724f, 1),
                Reflect("ending_shot_1_2_sky_", -650.5f, -1),
                Reflect("ending_shot_1_2_sky_", 650.5f, 1),
            } },
        };
    }
}
