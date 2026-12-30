using System.Runtime.CompilerServices;

// 仕組みの中だけで使うもの（internal）を、Editor の拡張とテストからも使えるようにする。
// アセンブリ名（各 .asmdef の name）を変えたらここも直す（合わないと internal が見えずコンパイルエラーになる）
[assembly: InternalsVisibleTo("ToriStudio.MemoryRogue.Editor")]
[assembly: InternalsVisibleTo("ToriStudio.MemoryRogue.Tests.EditMode")]
[assembly: InternalsVisibleTo("ToriStudio.MemoryRogue.Tests.PlayMode")]
