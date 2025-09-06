<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
    <xsl:template match="/">
        <html>
            <body style="background-color: rgb(236, 98, 98);">
                <h2 style="display:inline-block; border: 4px solid black; width: 100%; font-size: 2em; font-weight: bold; text-align: center; margin-bottom: 20px;">
                    <xsl:value-of select="main/head/header"/>
                </h2>
                <div style="width: 100%; display: inline-block; border: 2px solid black; text-align: center; font-weight: 300; font-size: 1.5em; margin-top: 0; margin-bottom: 2px;">
                    <xsl:value-of select="main/head/author"/>
                </div>
                <div style="width: 100%; display: inline-block; border: 2px solid black; text-align: center; font-weight: 300; font-size: 1.5em; margin-top: 0; margin-bottom: 2px;">
                    <xsl:value-of select="main/head/source"/>
                </div>
                <div style="display: block; margin: 20px; background-color:  rgb(238, 83, 83); box-shadow: 5px 5px 15px black;">
                    <xsl:for-each select="main/maininfo/*">
                        <p style="display: inline-block; margin-bottom: 7px; font-size: 1.3em; font-weight: 200;">
                            <xsl:value-of select="."/>
                        </p>
                    </xsl:for-each>
                </div>
                <div style="display: block; text-align: center; background-color: bisque; width: 100%;">
                    <xsl:for-each select="main/lowinfo/*">
                        <p style="display: inline-block; margin: 0 3px 0 3px; border: 1px solid gray; background-color: lightgray;">
                            <xsl:value-of select="."/>
                        </p>
                    </xsl:for-each>
                </div>
            </body>
        </html>
    </xsl:template>
</xsl:stylesheet>
