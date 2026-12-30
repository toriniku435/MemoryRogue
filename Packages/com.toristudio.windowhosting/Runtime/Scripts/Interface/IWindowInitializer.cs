namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// ウインドウのプレハブのルートに付ける組み立て役。生成の直後に Initialize が呼ばれる。
    /// internal なのは、作れるのを WindowInitializerBase の継承に限り、Presenter と破棄に触れるのを Handler だけにするため。
    /// </summary>
    internal interface IWindowInitializer
    {
        // Initialize で組み立てた、ウインドウを動かす Presenter（Handler はこれ越しに開閉する）
        IWindowPresenterBase Presenter { get; }

        void Initialize(WindowInitDataBase data);

        // Presenter を破棄する（Handler の Dispose から）
        void Dispose();
    }
}
