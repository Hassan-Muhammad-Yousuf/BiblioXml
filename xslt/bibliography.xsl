<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0"
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:lib="urn:biblioxml:library:1.0"
                xmlns:dc="http://purl.org/dc/elements/1.1/"
                exclude-result-prefixes="lib dc">

  <xsl:output method="xml"
              encoding="UTF-8"
              indent="yes"
              omit-xml-declaration="yes"
              doctype-system="about:legacy-compat"/>

  <xsl:strip-space elements="*"/>

  <xsl:param name="pageTitle" select="'BiblioXML Library'"/>
  <xsl:param name="sortBy" select="'title'"/>

  <xsl:variable name="effectiveSort">
    <xsl:choose>
      <xsl:when test="$sortBy = 'year'">year</xsl:when>
      <xsl:otherwise>title</xsl:otherwise>
    </xsl:choose>
</xsl:variable>

  <!-- Main library template -->
  <xsl:template match="/lib:library">
    <html lang="en">
      <head>
        <meta charset="UTF-8"/>
        <title><xsl:value-of select="$pageTitle"/></title>
        <link rel="stylesheet" href="bibliography.css"/>
      </head>

      <body>
        <h1><xsl:value-of select="$pageTitle"/></h1>

        <p class="summary">
          <xsl:value-of select="concat('Publications: ', count(*),
                                      ' (books: ', count(lib:book),
                                      ', articles: ', count(lib:article),
                                      ', theses: ', count(lib:thesis),
                                      '), citations: ', count(.//lib:cites))"/>
        </p>

        <xsl:choose>
          <xsl:when test="*">
            <p class="sorting">
              <xsl:value-of select="concat('Sorted by ', $effectiveSort)"/>
            </p>

            <ol class="publications">
              <xsl:choose>
                <xsl:when test="$effectiveSort = 'year'">
                  <xsl:apply-templates select="*">
                    <xsl:sort select="lib:year" data-type="number"/>
                    <xsl:sort select="dc:title"/>
                  </xsl:apply-templates>
                </xsl:when>

                <xsl:otherwise>
                  <xsl:apply-templates select="*">
                    <xsl:sort select="dc:title"/>
                  </xsl:apply-templates>
                </xsl:otherwise>
              </xsl:choose>
            </ol>
          </xsl:when>

          <xsl:otherwise>
            <p class="empty">No publications.</p>
          </xsl:otherwise>
        </xsl:choose>
      </body>
    </html>
  </xsl:template>

  <!-- Publication template -->
  <xsl:template match="lib:book | lib:article | lib:thesis">
    <li id="{@id}" class="{local-name()}">

      <span class="type">
        <xsl:value-of select="local-name()"/>
      </span>

      <xsl:text> </xsl:text>

      <span class="title">
        <xsl:value-of select="dc:title"/>
      </span>

      <xsl:text> by </xsl:text>

      <span class="creators">
        <xsl:for-each select="dc:creator">
          <xsl:value-of select="."/>
          <xsl:if test="position() != last()">
            <xsl:text>, </xsl:text>
          </xsl:if>
        </xsl:for-each>
      </span>

      <xsl:text> (</xsl:text>
      <xsl:value-of select="lib:year"/>
      <xsl:text>)</xsl:text>

      <div class="details">
        <xsl:apply-templates select="." mode="details"/>
      </div>

      <xsl:if test="lib:cites">
        <div class="cites">
          <xsl:text>Cites: </xsl:text>
          <xsl:apply-templates select="lib:cites"/>
        </div>
      </xsl:if>

    </li>
  </xsl:template>

  <!-- Book details -->
  <xsl:template match="lib:book" mode="details">
    <xsl:text>ISBN </xsl:text>
    <xsl:value-of select="lib:isbn"/>
  </xsl:template>

  <!-- Article details -->
  <xsl:template match="lib:article" mode="details">
    <em>
      <xsl:value-of select="lib:journal"/>
    </em>

    <xsl:if test="lib:doi">
      <xsl:text>, DOI </xsl:text>
      <a href="https://doi.org/{lib:doi}">
        <xsl:value-of select="lib:doi"/>
      </a>
    </xsl:if>
  </xsl:template>

  <!-- Thesis details -->
  <xsl:template match="lib:thesis" mode="details">
    <xsl:value-of select="lib:university"/>
    <xsl:text>, </xsl:text>
    <xsl:value-of select="lib:degree"/>
    <xsl:text> thesis</xsl:text>
  </xsl:template>

  <!-- Citation links -->
  <xsl:template match="lib:cites">
    <xsl:variable name="ref" select="@ref"/>

    <a href="#{$ref}">
      <xsl:value-of select="/lib:library/*[@id = $ref]/dc:title"/>
    </a>

    <xsl:if test="position() != last()">
      <xsl:text>, </xsl:text>
    </xsl:if>
  </xsl:template>

</xsl:stylesheet>
