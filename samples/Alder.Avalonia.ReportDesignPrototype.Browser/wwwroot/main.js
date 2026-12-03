try {
    const { dotnet } = await import("./_framework/dotnet.js");
    const runtime = await dotnet.create();
    await runtime.runMain(runtime.getConfig().mainAssemblyName, []);
    document.getElementById("startup")?.remove();
} catch (error) {
    console.error(error);
    const status = document.getElementById("startup");
    if (status) status.textContent = "报表设计器加载失败，请刷新页面重试。";
}
