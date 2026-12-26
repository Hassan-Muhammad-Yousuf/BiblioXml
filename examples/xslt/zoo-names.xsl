<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

    <xsl:output method="text"/>

    <xsl:template match="/">
        <xsl:text>Animals: </xsl:text>
        <xsl:value-of select="count(//tier)"/>
        <xsl:text>&#10;</xsl:text>

        <xsl:for-each select="//tier">
            <xsl:sort select="@name" data-type="text"/>

            <xsl:value-of select="@name"/>
            <xsl:text> (</xsl:text>
            <xsl:value-of select="."/>
            <xsl:text>)</xsl:text>

            <xsl:if test="ancestor::krankenstation">
                <xsl:text> [sick bay]</xsl:text>
            </xsl:if>

            <xsl:text>&#10;</xsl:text>
        </xsl:for-each>
    </xsl:template>

</xsl:stylesheet>
