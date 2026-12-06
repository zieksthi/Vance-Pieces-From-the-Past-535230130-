using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Vance.PuzzleToolkit.EditorTools
{
    /// <summary>
    /// Membuat Animator Controller untuk karakter utama secara otomatis:
    /// dua keadaan (Berdiri dan Jongkok), masing-masing dengan percampuran halus
    /// antara diam, jalan, dan lari. Pengguna hanya perlu menyeret file animasinya.
    /// </summary>
    public class AnimatorBuilderWindow : EditorWindow
    {
        const string Folder = "Assets/Animations";

        AnimationClip idle, walk, run, crouchIdle, crouchWalk;
        string controllerName = "ArthurVance";
        GameObject applyTo;

        [MenuItem("Vance/10. Karakter & Animasi", false, 22)]
        public static void Open()
        {
            var w = GetWindow<AnimatorBuilderWindow>("Animator Karakter");
            w.minSize = new Vector2(380, 420);
        }

        void OnGUI()
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Buat Animator Karakter", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Seret file animasi ke kotak di bawah, lalu tekan tombol di bawahnya. " +
                "Animator Controller lengkap dengan percampuran gerak dibuat otomatis.\n\n" +
                "Hanya Idle yang wajib. Yang kosong akan dilewati.",
                MessageType.Info);

            controllerName = EditorGUILayout.TextField("Nama", controllerName);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Berdiri", EditorStyles.boldLabel);
            idle = Clip("Diam (Idle)", idle);
            walk = Clip("Jalan (Walk)", walk);
            run = Clip("Lari (Run)", run);

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Jongkok", EditorStyles.boldLabel);
            crouchIdle = Clip("Jongkok diam", crouchIdle);
            crouchWalk = Clip("Jongkok jalan", crouchWalk);

            EditorGUILayout.Space(6);
            applyTo = (GameObject)EditorGUILayout.ObjectField("Pasang ke pemain (opsional)", applyTo, typeof(GameObject), true);

            EditorGUILayout.Space(10);
            using (new EditorGUI.DisabledScope(idle == null || string.IsNullOrWhiteSpace(controllerName)))
                if (GUILayout.Button("Buat Animator Controller", GUILayout.Height(32)))
                    Build();

            if (idle == null)
                EditorGUILayout.HelpBox("Isi minimal animasi Diam (Idle).", MessageType.Warning);

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Dari mana animasinya?", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Animasi jalan dan jongkok bisa diambil gratis di mixamo.com:\n" +
                "1. Unggah model karakter Anda (FBX), Mixamo akan memasang tulangnya otomatis.\n" +
                "2. Cari animasi: Idle, Walking, Running, Crouch Idle, Crouched Walking.\n" +
                "3. Unduh format FBX for Unity, With Skin untuk model, Without Skin untuk animasi lain.\n" +
                "4. Di Unity, klik file FBX-nya, tab Rig > Animation Type = Humanoid > Apply.",
                MessageType.None);
            if (GUILayout.Button("Buka mixamo.com")) Application.OpenURL("https://www.mixamo.com");
        }

        static AnimationClip Clip(string label, AnimationClip c)
        {
            return (AnimationClip)EditorGUILayout.ObjectField(label, c, typeof(AnimationClip), false);
        }

        void Build()
        {
            ProposalPresets.EnsureFolder(Folder);
            string path = AssetDatabase.GenerateUniqueAssetPath(Folder + "/" + controllerName + ".controller");
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);

            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("IsCrouching", AnimatorControllerParameterType.Bool);

            var sm = ctrl.layers[0].stateMachine;

            BlendTree standTree;
            var stand = ctrl.CreateBlendTreeInController("Berdiri", out standTree, 0);
            standTree.blendParameter = "Speed";
            standTree.AddChild(idle, 0f);
            if (walk != null) standTree.AddChild(walk, run != null ? 0.5f : 1f);
            if (run != null) standTree.AddChild(run, 1f);
            sm.defaultState = stand;

            if (crouchIdle != null || crouchWalk != null)
            {
                BlendTree crouchTree;
                var crouch = ctrl.CreateBlendTreeInController("Jongkok", out crouchTree, 0);
                crouchTree.blendParameter = "Speed";
                var ci = crouchIdle != null ? crouchIdle : idle;
                crouchTree.AddChild(ci, 0f);
                if (crouchWalk != null) crouchTree.AddChild(crouchWalk, 1f);

                var toCrouch = stand.AddTransition(crouch);
                toCrouch.hasExitTime = false;
                toCrouch.duration = 0.15f;
                toCrouch.AddCondition(AnimatorConditionMode.If, 0f, "IsCrouching");

                var toStand = crouch.AddTransition(stand);
                toStand.hasExitTime = false;
                toStand.duration = 0.15f;
                toStand.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsCrouching");
            }

            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string extra = "";
            if (applyTo != null)
            {
                var anim = applyTo.GetComponentInChildren<Animator>();
                if (anim != null)
                {
                    Undo.RecordObject(anim, "Pasang animator");
                    anim.runtimeAnimatorController = ctrl;
                    anim.applyRootMotion = false;   // pergerakan diatur CharacterController
                    EditorUtility.SetDirty(anim);
                    extra = "\n\nController dipasang ke '" + anim.gameObject.name + "'.";
                }
                else extra = "\n\nObjek '" + applyTo.name + "' belum punya komponen Animator.";

                var root = applyTo.GetComponent<CharacterController>() != null
                    ? applyTo
                    : (applyTo.GetComponentInParent<CharacterController>() != null ? applyTo.GetComponentInParent<CharacterController>().gameObject : applyTo);
                if (root.GetComponent<CharacterAnimator>() == null)
                {
                    Undo.AddComponent<CharacterAnimator>(root);
                    extra += "\nKomponen Character Animator ditambahkan ke '" + root.name + "'.";
                }
            }

            Selection.activeObject = ctrl;
            EditorGUIUtility.PingObject(ctrl);
            EditorUtility.DisplayDialog("Animator Karakter", "Dibuat: " + path + extra, "OK");
        }
    }
}
