using System.Runtime.CompilerServices;

// 仕組みの中だけで使うもの（internal）を、このパッケージの Editor とテストからも使えるようにする
[assembly: InternalsVisibleTo("ToriStudio.Framework2D.VContainer.Editor")]
[assembly: InternalsVisibleTo("ToriStudio.Framework2D.VContainer.Tests.EditMode")]
