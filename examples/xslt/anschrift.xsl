<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

    <xsl:output method="xml" encoding="UTF-8" indent="yes"/>

    <xsl:template match="/Person">
        <Anschrift>
            <xsl:copy-of select="Vorname"/>
            <xsl:copy-of select="Nachname"/>
            <xsl:copy-of select="Strasse"/>
            <xsl:copy-of select="PLZ"/>
            <xsl:copy-of select="Ort"/>
        </Anschrift>
    </xsl:template>

</xsl:stylesheet>
