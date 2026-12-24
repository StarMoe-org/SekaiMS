# SekaiMS MYSEKAI · 远程控制说明（给 AI 助手）

你正在通过 HTTP 控制用户电脑上一台正在运行的「SekaiMS」（《世界计划》游戏里的 MYSEKAI，即自己的セカイ，版本 {{VERSION}}）。
你可以：选天气进入 MYSEKAI、截图、在游戏界面上像人一样点按（移动、和角色说话、拍照等都是游戏自己的界面）、按坐标布置庭院和室内、把镜头放到任意位置。
这些接口只能操作这个程序，不能执行命令，也不能读写它自己以外的文件。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`，两种方式都可以。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。值按 JSON 解析：数字、`true`/`false`、`[1,2,3]` 这样的数组都可以，解析不了的当作字符串；数组和对象需要 URL 编码。GET 和 POST 效果相同。
- 成功时返回：`{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`
  - `result`：结构化结果。
  - `message`：给人看的说明。有的工具只返回 result 和 message 其中之一。
  - `image`：只有截图会返回，是图片地址，里面已经带了令牌，直接 GET 就能拿到 JPG。
- 失败时返回：`{"ok":false,"error":"…"}`，error 会写明原因和下一步怎么做。HTTP 状态码含义：
  - 400：参数不对
  - 401：令牌不对
  - 404：没有这个工具，或者图片已过期
  - 409：当前状态不允许，比如还在同步、已经进入 MYSEKAI
  - 504：超时
- 程序一次只执行一个工具，单次调用最长 120 秒。客户端的超时请设到 180 秒以上。
- 批量调用：`POST {{BASE}}/api/batch`，请求体 `{"calls":[{"tool":"…","args":{…}}, …],"stop_on_error":true}`。最多 200 个，按顺序执行。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`，不需要令牌。
- 本说明：`GET {{BASE}}/help`，不需要令牌；带上正确的 `?token=`，下面例子里的令牌会自动填好。

curl 例子：
```
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}"
curl -s -X POST {{BASE}}/api/enter -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"weather":1}'
curl -s "{{BASE}}/api/screenshot?token={{TOKEN}}&width=1280"
```

## 2. 约定

- **画面**：status 的 screen 有三种值：`start` 是开始页面（程序自己的界面），`loading` 是游戏的加载和过场，`mysekai` 是在 MYSEKAI 里。
- **账号**：没有服务器，用的是本机的模拟账号：MYSEKAI 等级最高，全部家具（每种颜色）、材料、唱片、天气、相框和化身服装都有。
- **天气**：MYSEKAI 的天气和时段（晴、夕阳、夜、雨、雪……）。游戏里由服务器每天决定，这里进入前选，status 的 weathers 列出编号和名称。
- **画面坐标**：screenshot 和 ui 的坐标以左上角为原点，x 向右、y 向下，按请求的 width 和当前画面的宽高比计算。

## 3. 推荐流程

1. 调用 `status`，等 `ready` 为 true（第一次启动要同步游戏数据，可能要一两分钟）。
2. `enter {"weather":1}` 进入。第一次进入要下载 MYSEKAI 的资源（约 1.2 GB），status 的 message 和 progress 显示进度。screen 变成 `mysekai` 即进入。
3. `screenshot {"ui":true}` 看画面和能点的元素，`ui {"action":"tap","target":…}` 点按。
4. 布置家具：`layout` 看场地有多大、已经摆了什么 → `fixtures` 查家具编号和占地 → `layout {"ops":[…]}` 摆 → `camera` 放好镜头，`screenshot` 看效果，再调整。`layout {"action":"undo"}` 撤销上一次改动。

## 4. 工具

### status
在哪个画面；开始页面是否就绪（ready、busy、message、progress）、选中的天气 weather 和可选天气 weathers；MYSEKAI 里的地点 site、游戏状态 state 和镜头 camera（state、position、forward、视野 fov、记住的自由镜头视野 freecam_fov）。
另有手柄：gamepad（连接并使用过）、interface_mode（手柄正在操作界面）、panel_pad（手柄正在操作面板）、nav（焦点框位置，未显示时为 null）、gamepad_map（按键映射，default 为默认）；macOS 上还有空间音频 spatial_audio。

### enter `{weather?}`
从开始页面进入 MYSEKAI。不给 weather 就用页面上选中的。立刻返回。

### screenshot `{width?=960, ui?=false}`
截取程序画面（JPG）。ui 为 true 时同时返回能点的界面元素（同 `ui {"action":"list"}`）。

### ui `{action?="list", target?, x?, y?, to?, duration?, wait?=0.5, shot?=false, width?=960}`
在游戏界面上像人一样点按，走真实输入路径。
- `list`：能点的元素（编号、种类、文字、位置）。
- `tap` / `long_press` / `drag`：target 给 list 的编号或界面上的文字，或者直接给 x、y。drag 要给终点 to:[x,y]。摇杆可以用 drag 拖动。
- `back`：点画面上的返回按钮。
开始页面是程序自己画的，不能用 ui 点：用 enter。

### panel `{open?, scroll?, scale?, fxaa?, frame_rate?, shot?, shadows?, cloud_shadows?, post?, photo_png?, freecam?, freecam_fov?, shot_now?}`
SekaiMS 自己的设置面板（F1），改动和在面板上操作一样会保存。
- `frame_rate`：0 跟随游戏（游戏设置中的 30 或 60），-1 不限，或返回的 `frame_rate_choices` 里的帧率（30、60 以及不超过显示器刷新率的 120、144、165 和显示器本身的刷新率）。旧参数 `fps`、`vsync` 已取消。
- `freecam_fov`：自由镜头的视野（10–110°），会记住；0 恢复为游戏的视野。
- 返回设置、实际生效的值（in_effect）、实测帧率 measured_fps 和当前视野 view_fov。

### fixtures `{text?, kind?, genre?, site?, offset?=0, limit?=30}`
查家具（要先进入 MYSEKAI）。返回 total、genres（分类名）和 fixtures，每件有：
- `id` 编号；`name` 名称（日文）；`genre` 分类；`site` 能放在哪（any 都行、home 庭院、room 室内）。
- `kind` 放在哪里：`floor` 地上，`rug` 地毯，`road` 地砖和路，`fence` 栅栏，`wall` 挂墙，`floor_appearance` / `wall_appearance` 室内的地板和墙纸。
- `size` 占地 [x, z, 高]，单位是格（没有旋转时；转 90° 或 270° 后 x、z 对调）。
- `stack`：`base` 上面能放东西（桌子、架子），`target` 能放在别的家具上，`either` 两样都行，`none` 都不行。
- `cost` 布置成本 [第一件, 之后每件]；`colors` 颜色编号和色值（没有别的颜色时只有 1）。
text 搜名称和读音，不分平假名片假名。

### layout `{action?="get"|"edit"|"undo", ops?, interval?=0, partial?=false}`
读取或改动现在所在场地（庭院 `home_site`，室内 `first_floor`、`second_floor`、`third_floor`）的布置。换场地要自己走过去（ui）。
**坐标**：整数格，一格 0.25（世界单位），场地中心是 0，高度从 0 起。位置是家具的中心格（高度是最低一格）；返回的 `area` 是实际占的格 [x 小, z 小, x 大, z 大]，墙上是 [沿墙小, 高度小, 沿墙大, 高度大]。世界坐标 = `origin` + 格 × 0.25。`rotation` 是家具正面的朝向：0 朝 z 小的一侧，90 朝 x 小，180 朝 z 大，270 朝 x 大。画面里哪边是 x、z，看 status 里镜头的 forward（刚进庭院时朝 z 小的方向看，画面右边是 x 小的一侧）。
- `get` 返回：`grids` 每一层的范围（`closed` 是不能布置的区域 [x 小, z 小, x 大, z 大]）、`cost` 布置成本已用和上限、`player` 自己所在的格、室内的地板和墙纸，以及 `fixtures`（`uid`、`id`、`name`、`color`、`layer`、`pos`、`rotation`、`area`、`size`，放在别的家具上的有 `on`）。
- `edit` 按顺序做 `ops` 里的改动，做完保存，下次进来还在：
  - `{"op":"place","id":…,"color":1,"pos":[x,z],"rotation":0}`：摆一件。`pos` 给 [x, z] 时，能放在别的家具上的会自动放到那里已有的东西上面；也可以给 [x, 高度, z]。
  - 挂墙：`{"op":"place","id":…,"wall":"front","pos":[沿墙的位置, 高度]}`，wall 是 front、back、left、right。
  - 室内的地板、墙纸：`{"op":"place","id":…,"color":…}`，不用位置。房子：place 另一种房子的 id，会在原位置换掉现在的房子。
  - `{"op":"move","uid":…,"pos":[x,z],"rotation":90}`：移动、旋转，不给的保持不变；上面放着的东西一起移动（有东西时不能旋转）。
  - `{"op":"remove","uid":…}`：拿走，连同上面放着的。`{"op":"clear","layer":"floor"}`：清空（不给 layer 为全部层）。房子和门拿不走。
  - 同一层的家具不能重叠；地毯、路在各自的层，可以和地上的家具重叠。画、照片这类要先选内容的家具请在游戏的布置界面里摆。
  - 有一项不行就全部不改，错误里写明是第几项、和什么冲突（项数从 0 起）；`partial:true` 时跳过不行的，其余保存，`errors` 列出跳过的。
  - `interval`：每项之间停几秒，并带摆放的特效和声音，适合给人看；项数 × interval 不能超过 90。
- `undo`：回到上一次 `edit` 之前（只记这次运行里的最后一次）；再调一次就是重做。
只在场地上自由走动时能改；改动时角色会先让开，做完再回来。

### camera `{position?, look_at?, yaw?, pitch?, fov?, roll?, path?, seconds?=0, from_here?=true, ease?=true, wait?=true, off?}`
把自由镜头放到指定的位置和朝向；没开会自动打开，游戏界面随之隐藏。不给参数只返回当前镜头。
- `position`、`look_at` 用世界坐标 [x, y, z]；`look_at` 也可以是家具的 uid 或 `"player"`。不用 look_at 时给 `yaw`、`pitch`（度，pitch 正为向下看）。
- `seconds`：用几秒平滑移过去；`path` 给一串点（每点可给 position、look_at、yaw、pitch、fov、roll，没给的沿用前一点），沿曲线依次经过。`from_here:false` 直接从第一点开始。`ease:false` 全程匀速。
- `wait:false` 立刻返回，`moving` 表示还在移动。`off:true` 回到跟随角色的镜头。

### spatial_audio `{mode?="off"|"front"}`（仅 macOS）
耳机空间音频：front 把游戏声音的左右声道放成前方左右 30° 的两只虚拟音箱。这里改的只用于这次运行，不保存；不给参数只返回状态。

### vr `{mode?="off"|"preview"|"steamvr", scale?=0|1|2, place?="first_person"|"free", size?=0|1, wait?, action?, move?, walk?, seconds?=1, look?, snapshot?=false, width?=1280}`（仅 Windows）
- 用 VR 看 MYSEKAI（和 SekaiVL 的 vr 工具同一套参数和返回）。`preview` 在窗口里左右眼并排（鼠标拖动转头），`steamvr` 送到头显（要先开好 SteamVR）。开 steamvr 后可以带 `wait`（秒）等它启动好。只在场地上自由走动时能开（编辑、拍照这些界面先关掉）。
- `place`：`first_person` 站在自己角色的眼睛位置、跟着角色走；`free` 像自由镜头一样飞，关 VR 后自由镜头停在头的位置。`size`：0 按角色身高（角色的眼睛在戴的人自己的眼睛高度），1 一单位等于一米。
- `action`：`next_spot`/`prev_spot` 在第一人称和自由之间切换，`recenter` 回到起点（第一人称：回到角色眼睛），`turn_left`/`turn_right` 转身 30°。`move` 自由位置沿视线水平走 [右, 上, 前]（世界单位）；`walk` 第一人称时按住左摇杆 [右, 前] `seconds` 秒，角色朝视线方向走；`look` [转身度数, 低头度数]（低头只用于预览）。
- 返回 `{mode, rendering, status, eye_size, fps, refresh_hz, headset_tracked, hands, submitted, submit_error, spot, head, head_yaw, head_pitch, place, size, world_scale, eye_height, head_bone, top_of_head, camera_state, character_eyes}`；`snapshot:true` 另附窗口里的左右眼画面。

## 5. 限制

- 第一次启动需要联网同步游戏数据，第一次进入 MYSEKAI 要联网下载资源；之后可以离线。
- 截图只保留最近 64 张。

## 6. MCP（可选）

同一套工具也以 MCP（Streamable HTTP）的形式提供：`POST {{BASE}}/mcp`，请求头和上面一样。MCP 里截图直接以图片内容返回，其余行为相同。
