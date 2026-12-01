using DragonSpark.Compose;
using DragonSpark.Model.Operations;
using System.Text;
using System.Xml;

namespace DragonSpark.Application.AspNet.Discovery;

public sealed class SitemapGenerator : ISitemapGenerator
{
	public static SitemapGenerator Default { get; } = new();

	SitemapGenerator() : this(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) {}

	readonly XmlWriterSettings _settings;

	public SitemapGenerator(UTF8Encoding encoding) : this(new XmlWriterSettings
	{
		Encoding = encoding,
		Indent   = false,
		Async    = true
	}) {}

	public SitemapGenerator(XmlWriterSettings settings) => _settings = settings;

	public async ValueTask<byte[]> Get(Stop<IReadOnlyList<SitemapEntry>> parameter)
	{
		var stream = new MemoryStream();

		await using (var writer = XmlWriter.Create(stream, _settings))
		{
			var (subject, _) = parameter;
			await writer.WriteStartDocumentAsync().Off();
			writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");

			foreach (var entry in subject)
			{
				writer.WriteStartElement("url");
				writer.WriteElementString("loc", entry.Location);
				writer.WriteElementString("lastmod",
				                          entry.LastModified.UtcDateTime.ToString("yyyy-MM-dd",
				                                                                  CultureInfo.InvariantCulture));
				await writer.WriteEndElementAsync().Off();
			}

			await writer.WriteEndElementAsync().Off();
			await writer.WriteEndDocumentAsync().Off();
		}

		return stream.ToArray();
	}
}