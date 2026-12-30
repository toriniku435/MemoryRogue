using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// コンポーネントは ComponentBase の下にあり、振る舞いのある物は ManagedComponentBase を継ぐ。どれも Awake / Start / Update を書かない。
    /// 例外は BootLoader だけ（準備してくれる持ち主がまだいない、起動のシーンの部品）。
    /// 準備は持ち主が InitializeUnder でまとめて行い、毎フレームの処理は準備が済むまで止まる、を型で保つため
    /// </summary>
    public sealed class ComponentHierarchyTests
    {
        private const BindingFlags DeclaredInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        private static readonly string[] ForbiddenMethods = { "Awake", "Start" };
        private static readonly string[] UpdateMethods = { "Update", "LateUpdate", "FixedUpdate" };

        // 基底のある土台（Framework2D.VContainer）と、それを継ぐゲームの両方を調べる
        private static System.Type[] GameTypes => typeof(ComponentBase).Assembly.GetTypes()
            .Concat(typeof(ToriStudio.MemoryRogue.Common.Boot.GameBoot).Assembly.GetTypes())
            .ToArray();

        [Test]
        public void NoComponentDerivesFromMonoBehaviourDirectly()
        {
            var offenders = GameTypes
                .Where(type => type.BaseType == typeof(MonoBehaviour) && type != typeof(ComponentBase))
                .Select(type => type.FullName)
                .ToList();

            Assert.IsEmpty(
                offenders,
                "MonoBehaviour を直接継いでいる（ManagedComponentBase か ComponentBase にする）:\n" + string.Join("\n", offenders));
        }

        [Test]
        public void NoComponentPreparesItselfInAwakeOrStart()
        {
            var offenders = Declaring(
                ForbiddenMethods,
                type => typeof(ComponentBase).IsAssignableFrom(type) && type.Name != "BootLoader");

            Assert.IsEmpty(
                offenders,
                "Awake / Start で準備している（ManagedComponentBase の OnInitialize にして持ち主から呼ぶ）:\n" + string.Join(
                    "\n",
                    offenders));
        }

        // Update を書くと、Initialize が済むまで止めておく ManagedComponentBase の関門を飛ばしてしまう
        [Test]
        public void NoComponentDeclaresItsOwnUpdate()
        {
            var offenders = Declaring(
                UpdateMethods,
                type => typeof(ComponentBase).IsAssignableFrom(type) && type != typeof(ManagedComponentBase));

            Assert.IsEmpty(
                offenders,
                "Update / LateUpdate を書いている（ManagedComponentBase の OnUpdate / OnLateUpdate を override する）:\n" + string.Join(
                    "\n",
                    offenders));
        }

        private System.Collections.Generic.List<string> Declaring(
            string[] methodNames,
            System.Func<System.Type, bool> filter)
        {
            return GameTypes
                .Where(filter)
                .SelectMany(type => methodNames
                    .Where(name => type.GetMethod(name, DeclaredInstance, null, System.Type.EmptyTypes, null) != null)
                    .Select(name => $"{type.FullName}.{name}"))
                .ToList();
        }
    }
}
