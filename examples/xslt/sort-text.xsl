<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

    <xsl:output method="text"/>

    <xsl:template match="/">
        Text sorting:
        <xsl:for-each select="/list/n">
            <xsl:sort select="." data-type="text"/>
            <xsl:value-of select="."/>
            <xsl:text> </xsl:text>
        </xsl:for-each>

        <xsl:text>&#10;Numeric sorting: </xsl:text>
        <xsl:for-each select="/list/n">
            <xsl:sort select="." data-type="number"/>
            <xsl:value-of select="."/>
            <xsl:text> </xsl:text>
        </xsl:for-each>
    </xsl:template>

</xsl:stylesheet>
