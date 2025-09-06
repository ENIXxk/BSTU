<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
    <xsl:template match="/">
        <html>
            <body>
                <h2><xsl:value-of select="main/header"/></h2>
                <table border="1">
                    <tr bgcolor="#9acd32">
                        <th>Студент</th>
                        <th>Оценка</th>
                    </tr>
                    <xsl:for-each select="main/attest/students/student">
                        <xsl:variable name="i" select="position()"/>
                        <tr>
                            <td><xsl:value-of select="."/></td>
                            <td>
                                <xsl:attribute name="style">
                                    <xsl:choose>
                                        <xsl:when test="/main/attest/grades/grade[$i] &lt; 4">background-color: red;</xsl:when>
                                        <xsl:when test="/main/attest/grades/grade[$i] &gt; 8">background-color: green;</xsl:when>
                                        <xsl:otherwise>background-color: white;</xsl:otherwise>
                                    </xsl:choose>
                                </xsl:attribute>
                                <xsl:value-of select="/main/attest/grades/grade[$i]"/>
                            </td>
                        </tr>
                    </xsl:for-each>
                </table>
            </body>
        </html>
    </xsl:template>
</xsl:stylesheet>
