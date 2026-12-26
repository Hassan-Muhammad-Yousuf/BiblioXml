using System.Diagnostics;

namespace BiblioXml.Tests;

public class CliTransformTests
{
    [Fact]
    public void Transform_WithValidFiles_ReturnsTransformedXml()
    {
        string projectRoot = FindProjectRoot();

#if DEBUG
        const string configuration = "Debug";
#else
        const string configuration = "Release";
#endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        Assert.True(File.Exists(cliPath), $"CLI not found: {cliPath}");

        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string xmlPath = Path.Combine(tempDirectory, "input.xml");
            string xsltPath = Path.Combine(tempDirectory, "style.xsl");

            File.WriteAllText(
                xmlPath,
                "<person><name>Hassan</name></person>");

            File.WriteAllText(xsltPath, """
                <xsl:stylesheet version="1.0"
                    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                    <xsl:template match="/">
                        <result>
                            <xsl:value-of select="/person/name"/>
                        </result>
                    </xsl:template>
                </xsl:stylesheet>
                """);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = tempDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(cliPath);
            startInfo.ArgumentList.Add("transform");
            startInfo.ArgumentList.Add(xmlPath);
            startInfo.ArgumentList.Add(xsltPath);

            using var process = Process.Start(startInfo)!;

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            Assert.True(
                process.ExitCode == 0,
                $"CLI failed. Error: {error}. Output: {output}");

            Assert.Contains("<result>Hassan</result>", output);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void Transform_WithParameter_PassesParameterToStylesheet()
    {
        string projectRoot = FindProjectRoot();

    #if DEBUG
        const string configuration = "Debug";
    #else
        const string configuration = "Release";
    #endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string xmlPath = Path.Combine(tempDirectory, "input.xml");
            string xsltPath = Path.Combine(tempDirectory, "style.xsl");

            File.WriteAllText(xmlPath, "<person/>");

            File.WriteAllText(xsltPath, """
                <xsl:stylesheet version="1.0"
                    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                    <xsl:param name="name"/>
                    <xsl:template match="/">
                        <greeting>
                            <xsl:value-of select="$name"/>
                        </greeting>
                    </xsl:template>
                </xsl:stylesheet>
                """);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = tempDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(cliPath);
            startInfo.ArgumentList.Add("transform");
            startInfo.ArgumentList.Add(xmlPath);
            startInfo.ArgumentList.Add(xsltPath);
            startInfo.ArgumentList.Add("--param");
            startInfo.ArgumentList.Add("name=Hassan");

            using var process = Process.Start(startInfo)!;

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            Assert.True(
                process.ExitCode == 0,
                $"CLI failed. Error: {error}. Output: {output}");

            Assert.Contains("<greeting>Hassan</greeting>", output);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void Transform_WithOutputOption_WritesTransformedFile()
    {
        string projectRoot = FindProjectRoot();

    #if DEBUG
        const string configuration = "Debug";
    #else
        const string configuration = "Release";
    #endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string xmlPath = Path.Combine(tempDirectory, "input.xml");
            string xsltPath = Path.Combine(tempDirectory, "style.xsl");
            string outputPath = Path.Combine(tempDirectory, "result.xml");

            File.WriteAllText(xmlPath, "<person><name>Hassan</name></person>");

            File.WriteAllText(xsltPath, """
                <xsl:stylesheet version="1.0"
                    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                    <xsl:template match="/">
                        <result>
                            <xsl:value-of select="/person/name"/>
                        </result>
                    </xsl:template>
                </xsl:stylesheet>
                """);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = tempDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(cliPath);
            startInfo.ArgumentList.Add("transform");
            startInfo.ArgumentList.Add(xmlPath);
            startInfo.ArgumentList.Add(xsltPath);
            startInfo.ArgumentList.Add("--out");
            startInfo.ArgumentList.Add(outputPath);

            using var process = Process.Start(startInfo)!;

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            Assert.True(
                process.ExitCode == 0,
                $"CLI failed. Error: {error}. Output: {output}");

            Assert.True(File.Exists(outputPath));
            Assert.Contains("<result>Hassan</result>", File.ReadAllText(outputPath));
            Assert.Contains($"Wrote {outputPath}.", output);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void Transform_WithInvalidParameter_ReturnsExitCodeOne()
    {
        string projectRoot = FindProjectRoot();

    #if DEBUG
        const string configuration = "Debug";
    #else
        const string configuration = "Release";
    #endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string xmlPath = Path.Combine(tempDirectory, "input.xml");
            string xsltPath = Path.Combine(tempDirectory, "style.xsl");

            File.WriteAllText(xmlPath, "<person/>");
            File.WriteAllText(xsltPath, """
                <xsl:stylesheet version="1.0"
                    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                    <xsl:template match="/">
                        <result/>
                    </xsl:template>
                </xsl:stylesheet>
                """);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = tempDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(cliPath);
            startInfo.ArgumentList.Add("transform");
            startInfo.ArgumentList.Add(xmlPath);
            startInfo.ArgumentList.Add(xsltPath);
            startInfo.ArgumentList.Add("--param");
            startInfo.ArgumentList.Add("invalidparameter");

            using var process = Process.Start(startInfo)!;

            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            Assert.Equal(1, process.ExitCode);
            Assert.Contains("Expected name=value", output);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void Transform_WithMissingStylesheet_ReturnsExitCodeOne()
    {
        string projectRoot = FindProjectRoot();

    #if DEBUG
        const string configuration = "Debug";
    #else
        const string configuration = "Release";
    #endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string xmlPath = Path.Combine(tempDirectory, "input.xml");
            string missingStylesheet = Path.Combine(
                tempDirectory, "missing.xsl");

            File.WriteAllText(xmlPath, "<person/>");

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = tempDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(cliPath);
            startInfo.ArgumentList.Add("transform");
            startInfo.ArgumentList.Add(xmlPath);
            startInfo.ArgumentList.Add(missingStylesheet);

            using var process = Process.Start(startInfo)!;

            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            Assert.Equal(1, process.ExitCode);
            Assert.Contains("Stylesheet not found", output);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void Transform_WithInvalidStylesheet_ReturnsExitCodeTwo()
    {
        string projectRoot = FindProjectRoot();

    #if DEBUG
        const string configuration = "Debug";
    #else
        const string configuration = "Release";
    #endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string xmlPath = Path.Combine(tempDirectory, "input.xml");
            string xsltPath = Path.Combine(tempDirectory, "invalid.xsl");

            File.WriteAllText(xmlPath, "<person/>");

            File.WriteAllText(xsltPath, """
                <xsl:stylesheet version="1.0"
                    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                    <xsl:template match="/">
                        <xsl:unknown-element/>
                    </xsl:template>
                </xsl:stylesheet>
                """);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = tempDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(cliPath);
            startInfo.ArgumentList.Add("transform");
            startInfo.ArgumentList.Add(xmlPath);
            startInfo.ArgumentList.Add(xsltPath);

            using var process = Process.Start(startInfo)!;

            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            Assert.Equal(2, process.ExitCode);
            Assert.Contains("XSLT problem:", output);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void Transform_WithMissingArguments_ReturnsExitCodeOne()
    {
        string projectRoot = FindProjectRoot();

    #if DEBUG
        const string configuration = "Debug";
    #else
        const string configuration = "Release";
    #endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add(cliPath);
        startInfo.ArgumentList.Add("transform");

        using var process = Process.Start(startInfo)!;

        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        Assert.Equal(1, process.ExitCode);
        Assert.Contains("transform <xml-file> <stylesheet-file>", output);
    }

    [Fact]
    public void Transform_WithOutputOption_WritesUtf8WithoutBom()
    {
        string projectRoot = FindProjectRoot();

    #if DEBUG
        const string configuration = "Debug";
    #else
        const string configuration = "Release";
    #endif

        string cliPath = Path.Combine(
            projectRoot,
            "src",
            "BiblioXml.Cli",
            "bin",
            configuration,
            "net10.0",
            "BiblioXml.Cli.dll");

        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string xmlPath = Path.Combine(tempDirectory, "input.xml");
            string xsltPath = Path.Combine(tempDirectory, "style.xsl");
            string outputPath = Path.Combine(tempDirectory, "result.xml");

            File.WriteAllText(xmlPath, "<person/>");

            File.WriteAllText(xsltPath, """
                <xsl:stylesheet version="1.0"
                    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
                    <xsl:output method="xml" encoding="UTF-16"/>
                    <xsl:template match="/">
                        <result>Hassan</result>
                    </xsl:template>
                </xsl:stylesheet>
                """);

            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add(cliPath);
            startInfo.ArgumentList.Add("transform");
            startInfo.ArgumentList.Add(xmlPath);
            startInfo.ArgumentList.Add(xsltPath);
            startInfo.ArgumentList.Add("--out");
            startInfo.ArgumentList.Add(outputPath);

            using var process = Process.Start(startInfo)!;

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            Assert.True(
                process.ExitCode == 0,
                $"CLI failed. Error: {error}. Output: {output}");

            byte[] bytes = File.ReadAllBytes(outputPath);

            Assert.False(
                bytes.Length >= 3 &&
                bytes[0] == 0xEF &&
                bytes[1] == 0xBB &&
                bytes[2] == 0xBF,
                "Output must not contain a UTF-8 BOM.");

            string result = System.Text.Encoding.UTF8.GetString(bytes);

            Assert.Contains("encoding=\"utf-8\"", result);
            Assert.Contains("<result>Hassan</result>", result);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    private static string FindProjectRoot()
    {
        string directory = AppContext.BaseDirectory;

        while (!Directory.Exists(Path.Combine(directory, ".git")))
        {
            directory = Directory.GetParent(directory)?.FullName
                ?? throw new DirectoryNotFoundException("Project root not found.");
        }

        return directory;
    }
}