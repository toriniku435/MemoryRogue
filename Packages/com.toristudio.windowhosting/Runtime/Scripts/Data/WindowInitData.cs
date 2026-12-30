namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// ウインドウを生成するときに渡す初期化データの基底。どのプレハブを生成するかは IWindowPrefabLoader が決める。
    /// 型引数なしのこの基底は、ローダーと Initializer が種類を問わず受け取るためだけにある。継承するのは WindowInitData&lt;TShowData&gt;。
    /// </summary>
    public abstract class WindowInitDataBase
    {
    }

    /// <summary>
    /// ウインドウの初期化データ。TShowData は開くときに渡すもので、WindowHostingFacade.Create は WindowHandler&lt;TShowData&gt; を返す。
    /// 開くときに何も要らないウインドウは EmptyShowData にする（開く種類を1つにまとめ、Handler と Presenter の約束を1通りにするため）
    /// </summary>
    public abstract class WindowInitData<TShowData> : WindowInitDataBase where TShowData : WindowShowData
    {
    }

    /// <summary>ウインドウを開くときに渡すデータの基底（Handler の Show に渡す）</summary>
    public abstract class WindowShowData
    {
    }

    /// <summary>開くときに何も要らないウインドウの表示データ。Handler は拡張メソッドの Show() で開ける</summary>
    public sealed class EmptyShowData : WindowShowData
    {
        public static readonly EmptyShowData Instance = new EmptyShowData();

        private EmptyShowData()
        {
        }
    }
}
