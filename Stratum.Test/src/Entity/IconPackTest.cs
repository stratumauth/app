// Copyright (C) 2027 jmh
// SPDX-License-Identifier: GPL-3.0-only

using System.IO;
using System.Linq;
using ProtoBuf;
using SkiaSharp;
using Stratum.Core.Entity;
using Xunit;

namespace Stratum.Test.Entity
{
    public class IconPackTest
    {
        [Fact]
        public void Deserialize_ok()
        {
            using var stream = File.OpenRead(Path.Join("data", "iconpack.iconpack"));
            var pack = Serializer.Deserialize<IconPack>(stream);

            Assert.Equal("Test Icons", pack.Name);
            Assert.Equal("Icon pack used by unit tests", pack.Description);
            Assert.Equal("https://github.com/stratumauth/app", pack.Url);

            Assert.Equal(new[] { "github", "microsoft", "dropbox" }, pack.Icons.Select(i => i.Name));
            Assert.Equal(new[] { 1208, 614, 2211 }, pack.Icons.Select(i => i.Data.Length));

            Assert.All(pack.Icons, icon =>
            {
                using var codec = SKCodec.Create(new SKMemoryStream(icon.Data));
                Assert.NotNull(codec);
                Assert.Equal(SKEncodedImageFormat.Png, codec.EncodedFormat);
            });
        }
    }
}
