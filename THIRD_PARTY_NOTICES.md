# Third-Party Notices / 第三方声明

This project adapts ideas from the third-party work listed below. The original
source code was not copied; the licence text is reproduced verbatim as required
by its terms. / 本项目的相关实现改编了下列第三方项目的思路，未复制其源代码；其许可证原文按许可条款随附如下。

## AIOTrader-For-SPT

- Author: **bluehead** (GitHub: [@bluehead24](https://github.com/bluehead24))
- Repository: <https://github.com/bluehead24/AIOTrader-For-SPT>
- License: **MIT License**, Copyright (c) 2025 bluehead
- Referenced parts: `InsertLockedPlate` / `InsertAmmoPack` in `AddAIOTrader.cs` (adapted into the catalogue generator) and the custom-trader API usage in the AIO Trader implementation.
- 原项目许可证原文如下，取自该仓库根目录的 `LICENSE` 文件：

```text
MIT License

Copyright (c) 2025 bluehead

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Lotus4.0

- Authors: **LunnayalunaLotus**; contributors: **LycorisOni** (GitHub: [@LycorisOni](https://github.com/LycorisOni))
- Repository: <https://github.com/LycorisOni/Lotus4.0>
- License: **MIT License**, Copyright (c) 2026 LycorisOni
- Referenced parts: as a data-format and API reference when building the native quest template and localisation for "First Contact". Specifically, the `CounterCreator` → `Elimination` → `Kills` condition and weapon-filter shape and the `AvailableForStart` / `AvailableForFinish` condition buckets in `db/CustomQuests/6747208ef022cbbfc65c41bf/Quests/Lotus_quests.json`; the `items` / `upd.StackObjectsCount` structure of item rewards; and the `{questId} name` / `{questId} description` locale-key convention in `Locales/en.json`. `Lotus.cs` and `TraderHelper.cs` were read only as an API comparison for custom traders. Our quest template, conditions, rewards, unlock handling and text are independently implemented in `Server/FirstContactService.cs` and `Server/FirstContactTexts.cs`; no Lotus source code, data tables, quest text or images were copied, and the mod does not depend on Lotus4.0, an older SPT version or WTT-CommonLib at runtime.
- 参考内容：开发《初次联系》的原生任务模板与本地化时，仅将 Lotus4.0 作为数据格式与接口对照。具体参考了 `db/CustomQuests/6747208ef022cbbfc65c41bf/Quests/Lotus_quests.json` 中 `CounterCreator` → `Elimination` → `Kills` 的条件与武器筛选写法、`AvailableForStart` / `AvailableForFinish` 条件分组，`Item` 奖励的 `items` 与 `upd.StackObjectsCount` 结构，以及 `Locales/en.json` 的 `{questId} name` / `{questId} description` 本地化键写法；`Lotus.cs` 与 `TraderHelper.cs` 仅作自定义商人接口的对照阅读。本项目的任务模板、条件、奖励、解锁与文本独立实现在 `Server/FirstContactService.cs` 与 `Server/FirstContactTexts.cs`，未复制其源代码、数据表、任务文案或图片，运行时也不依赖 Lotus4.0、旧版 SPT 或 WTT-CommonLib。
- 原项目许可证原文如下，取自该仓库根目录的 `LICENSE` 文件：

```text
MIT License

Copyright (c) 2026 LycorisOni

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Chen Qianyu trader avatar / 陈千语商人头像

- Source: a local 622×822 PNG supplied to the project by its owner on 2026-12-21, with explicit authorization to crop it into the 512×512 `Server/Data/avatars/kei.jpg` used for the existing trader record.
- No source repository or separate third-party license metadata was supplied with the image; it was not copied from a third-party code repository. The filename and technical trader key remain `kei` for save and configuration compatibility.
- 来源：项目所有者在 2026-12-21 提供的本地 622×822 PNG，并明确授权裁剪为 512×512 的 `Server/Data/avatars/kei.jpg`，用于既有商人记录。未随图提供来源仓库或独立第三方许可证信息；该图并非从第三方代码仓库复制。为兼容存档与配置，文件名及商人技术键仍为 `kei`。
