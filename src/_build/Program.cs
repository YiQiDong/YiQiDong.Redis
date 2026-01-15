
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using _build;
using Quick.Build;
using YiQiDong.Agent.AgentTypes.TextConfigs;
using YiQiDong.Protocol.V1.Model;

var appFolder = QbFolder.GetAppFolder();
if (appFolder == Environment.CurrentDirectory)
    Environment.CurrentDirectory = Path.GetFullPath("../../../../../");

//准备目录变量
var baseFolder = Environment.CurrentDirectory;

if (!Directory.Exists("bin"))
    Directory.CreateDirectory("bin");

var Id = "redis";
var Name = "Redis";
var workspaceName = "common-binaries";

GithubCommonBinariesUtils.BuildImage(Id, Name, workspaceName, Id, (version, rid) =>
{
    var textConfigsConfigModel = new ConfigModel()
    {
        ContainerMetaInfos = new[]
        {
            new ContainerMetaInfo()
            {
                StartFileName="bin/redis-server",
                StartArguments= "conf/redis.conf",
                WorkingDir = "$CONTAINER_DIR",
                Path = new[] { "$IMAGE_DIR" },
                ContainerFolders = new Dictionary<string, string>()
                {
                    ["$IMAGE_DIR/conf"] = "$CONTAINER_DIR/conf"
                },
                ConfigFolders = new []{ "$CONTAINER_DIR/conf" }
            }
        }
    };
    return new ImageInfo()
    {
        DefaultId = Id,
        Name = Name,
        Version = version,
        Tags = new[] { "缓存" },
        BuildTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
        Description = "Redis 是一个强大的内存数据结构存储，用作数据库、缓存和消息代理。",
        Platform = new[] { rid },
        AgentType = nameof(YiQiDong.Agent.AgentTypes.TextConfigs),
        AgentConfig = JsonNode.Parse(JsonSerializer.Serialize(textConfigsConfigModel, new JsonSerializerOptions()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        })).AsObject()
    };
});
//打开窗口
QbGui.OpenFolder("bin");
