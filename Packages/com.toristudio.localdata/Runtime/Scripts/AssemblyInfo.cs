using System.Runtime.CompilerServices;

// 仕組みの中だけで使うもの（internal）を、このパッケージのテストからも使えるようにする
[assembly: InternalsVisibleTo("ToriStudio.LocalData.Tests.EditMode")]
