<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

    <xsl:output method="text"/>

    <xsl:template match="/">
        First animal:
        <xsl:value-of select="//tier"/>
        <xsl:text>&#10;Names: </xsl:text>
        <xsl:for-each select="//tier">
            <xsl:value-of select="@name"/>
            <xsl:text> </xsl:text>
        </xsl:for-each>
        <xsl:text>&#10;Count: </xsl:text>
        <xsl:value-of select="count(//tier)"/>
    </xsl:template>

</xsl:stylesheet>
