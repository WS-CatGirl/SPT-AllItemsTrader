# Third-Party Notices / 第三方声明

This project adapts ideas from the third-party work listed below and also used
the test-only plugin listed here as a development-testing aid. For the adapted
works, the original source code was not copied. The test-only plugin was not
used as an implementation reference, is not bundled, and is not a runtime
dependency. The licence texts are reproduced verbatim as required by their
terms. / 本项目的相关实现改编了下列第三方项目的思路，并在开发测试中使用了一个仅作测试辅助的插件；改编部分未复制其源代码，测试插件也未作为实现参考、未随项目分发且不是运行时依赖。许可证原文按许可条款随附如下。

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

## SPT-Skipper

- Original author: **Terkoiz**
- Maintained fork used for testing: **acidphantasm** — <https://github.com/acidphantasm/SPT-Skipper> (checked out locally at commit `b133f2cb1e2dafea438181508df8846b3fa97330`, tag `1.1.5`)
- License: **NCSA Open Source License**, Copyright (c) 2024 Terkoiz. All rights reserved.
- Use and scope: used only during in-game development testing to skip quest steps and advance test scenarios. This project's implementation was not based on its code; the plugin is not bundled, copied into this repository, or required at runtime. Testing results distinguish skipped steps from native-flow verification.
- 鸣谢与范围：感谢原作者 Terkoiz 和本机测试所用维护分支的作者 acidphantasm。本插件仅在开发实机测试时用于跳过任务步骤、推进测试场景；本项目的实现没有参考其代码，插件未随项目分发，也不是运行时依赖。测试记录中仍区分“跳步推进”和“原生流程验证”。
- 许可证原文如下，取自上述本地检出根目录的 `LICENSE` 文件（原文行尾的两个空格仅用于 Markdown 换行；此处只去掉行尾填充空格，许可文字不变）：

```text
# NCSA Open Source License

Copyright (c) 2024 Terkoiz. All rights reserved.

Developed by: Terkoiz

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
with the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

* Redistributions of source code must retain the above copyright notice,
this list of conditions and the following disclaimers.

* Redistributions in binary form must reproduce the above copyright notice,
this list of conditions and the following disclaimers in the documentation
and/or other materials provided with the distribution.

* Neither the names of Terkoiz, nor the names of
its contributors may be used to endorse or promote products derived from
this Software without specific prior written permission.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS
OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL
THE CONTRIBUTORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES
OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE,
ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
OTHER DEALINGS WITH THE SOFTWARE.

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
