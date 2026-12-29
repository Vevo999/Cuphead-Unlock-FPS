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

            public Cut(string start, float line, int side, params string[] skip)
            {
                this.start = start;
                this.line = line;
                this.side = side;
                this.skip = skip;
            }
        }

        private static readonly Dictionary<string, Cut[]> cuts = new Dictionary<string, Cut[]>
        {
            { "scene_level_pirate", new[]
            {
                new Cut("pirate_boat_transition_", 535f, 1, "0014", "0002"),
                new Cut("pirate_whaleboat_beam_charge_", 535f, 1),
                new Cut("pirate_whaleboat_death_", 535f, 1),
                new Cut("pirate_whaleboat_idle_", 535f, 1),
            } },
            { "scene_level_dice_palace_chips", new[]
            {
                new Cut("chipstack_intro_final_", 415f, 1, "0051", "0052", "0007", "0032", "0029", "0050", "0031", "0011", "0017", "0024", "0035"),
            } },
            { "scene_level_dice_palace_rabbit", new[]
            {
                new Cut("kingdice_rabbit_intro_handsolo_", 455f, 1, "0005"),
            } },
            { "scene_level_flying_genie", new[]
            {
                new Cut("genie_ph3_death_", 316f, 1, "0013", "0007", "0014"),
                new Cut("genie_ph3_face_attack_", 316f, 1, "0011", "0009", "0008", "0013"),
                new Cut("genie_ph3_idle_", 316f, 1, "0014", "0023", "0012"),
                new Cut("genie_ph3_intro_", 316f, 1),
            } },
            { "scene_level_airplane", new[]
            {
                new Cut("ph2_dogcopter_eat_", 800f, 1, "0093", "0046", "0137", "0130", "0133", "0092", "0132", "0121", "0117", "0131", "0097", "0115", "0120", "0118"),
                new Cut("ph2_dogcopter_eat_topper_", 800f, 1),
                new Cut("ph3_dogcopter_rotate_camera_", 800f, 1),
                new Cut("ph3_dogcopter_rotate_camera_out_", 800f, 1, "0017"),
                new Cut("ph3_dogcopter_rotated_idle_", 800f, 1, "0008"),
                new Cut("ph3_dogcopter_rotated_idle_jaw_", 800f, 1, "0001", "0003", "0005"),
                new Cut("ph3_dogcopter_screen_grab_", 800f, 1),
                new Cut("ph3_dogcopter_screen_grab_a_", 800f, 1),
                new Cut("ph3_dogcopter_screen_grab_b_", 800f, 1, "0005", "0001", "0014", "0006", "0013"),
                new Cut("ph3_dogcopter_sideways_death_", 800f, 1),
                new Cut("ph3_dogcopter_sideways_death_jaw_", 800f, 1),
                new Cut("ph3_right_paw_", 800f, 1),
                new Cut("ph3_right_paw_merge_", 800f, 1),
                new Cut("ph3_dogcopter_rotate_camera_", -800f, -1, "0026", "0024"),
                new Cut("ph3_dogcopter_rotate_camera_out_", -800f, -1),
                new Cut("ph3_dogcopter_screen_grab_", -800f, -1, "0009", "0004", "0006", "0026", "0007", "0010", "0003"),
                new Cut("ph3_left_paw_", -800f, -1),
                new Cut("ph3_left_paw_merge_", -800f, -1),
            } },
            { "scene_level_rum_runners", new[]
            {
                new Cut("rumrunners_ph3_anteater_nose_", -800f, -1, "0011", "0010", "0019", "0014", "0013"),
                new Cut("rumrunners_ph3_anteater_nose_down_", -800f, -1, "0039"),
                new Cut("rumrunners_ph3_anteater_nose_down_topper_", -800f, -1),
                new Cut("rumrunners_ph3_anteater_nose_up_", -800f, -1),
                new Cut("rumrunners_ph3_anteater_nose_up_topper_", -800f, -1),
            } },
            { "scene_level_old_man", new[]
            {
                new Cut("mountain_ph1_cauldron_attack_", 884f, 1, "0046"),
                new Cut("mountain_ph1_cauldron_attack_alt_", 884f, 1),
                new Cut("mountain_ph1_idle_", 884f, 1, "0012", "0033"),
                new Cut("mountain_ph1_idle_hand_", 884f, 1, "0031", "0008", "0015", "0009", "0011", "0030", "0012", "0024", "0032", "0010"),
                new Cut("omm_goose_attack_", 884f, 1, "0051", "0135"),
                new Cut("omm_goose_attack_front_hand_", 884f, 1, "0102", "0097", "0134", "0130", "0100", "0055", "0058", "0070b", "0061", "0070c", "0056"),
                new Cut("omm_ph1_2_transition_body_", 884f, 1, "0078", "0004", "0080", "0077"),
                new Cut("omm_ph1_bear_attack_body_", 884f, 1, "0161"),
                new Cut("omm_ph1_bear_attack_body_alt_", 884f, 1),
                new Cut("omm_ph1_bear_attack_left_hand_", 884f, 1, "0105", "0088", "0109", "0171a", "0100", "0108"),
                new Cut("omm_ph1_intro_omm_face_", 884f, 1, "0048", "0033", "0027", "0015", "0001a", "0045", "0001b", "0036", "0039"),
                new Cut("omm_ph2_3_transition_", 465f, 1, "0114", "0151", "0139", "0067", "0056", "0063", "0073", "0066", "0146", "0142"),
                new Cut("omm_ph2_3_transition_", -1215f, -1, "0144", "0120", "0149", "0152", "0114", "0058", "0139", "0141", "0154", "0140", "0067", "0143", "0153", "0148", "0150", "0147", "0073", "0146", "0142"),
            } },
            { "scene_level_saltbaker", new[]
            {
                new Cut("saltbaker_ph02_hit_reaction_a_", 800f, 1),
                new Cut("saltbaker_ph02_hit_reaction_b_", 800f, 1),
                new Cut("saltbaker_ph02_hit_reaction_c_", 800f, 1),
                new Cut("saltbaker_ph02_hit_reaction_d_", 800f, 1),
                new Cut("saltbaker_ph02_idle_", 800f, 1),
                new Cut("saltbaker_ph02_intro_", 800f, 1, "0063", "0068", "0056", "0057", "0043", "0061", "0041", "0067", "0071"),
                new Cut("saltbaker_ph02_mint_attack_a_", 800f, 1),
                new Cut("saltbaker_ph02_mint_attack_b_", 800f, 1, "0005", "0002"),
                new Cut("saltbaker_ph2_foreground_hand_", 800f, 1),
                new Cut("saltbaker_ph02_hand_a_", -800f, -1, "0009", "0024", "0032", "0012", "0016", "0041", "0011", "0010", "0013", "0008", "0017", "0037", "0040", "0038", "0023"),
                new Cut("saltbaker_ph02_hand_b_", -800f, -1, "0008", "0028", "0012", "0026", "0010", "0019", "0005", "0036", "0009", "0021", "0006", "0035", "0018", "0013", "0020", "0014", "0004", "0025", "0050", "0016", "0017", "0007", "0049", "0051"),
                new Cut("saltbaker_ph2_foreground_hand_", -800f, -1),
            } },
        };
    }
}
