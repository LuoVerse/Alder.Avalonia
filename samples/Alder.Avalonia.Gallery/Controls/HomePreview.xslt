<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:g="using:Alder.Avalonia.Gallery.Controls">
  <xsl:param name="card" />
  <xsl:output method="xml" encoding="utf-8" />
  <xsl:template match="/">
    <xsl:if test="count(/*/*/g:ExampleCard[@x:Name=$card]) != 1">
      <xsl:message terminate="yes">Expected exactly one featured example card.</xsl:message>
    </xsl:if>
    <xsl:apply-templates />
  </xsl:template>
  <xsl:template match="@*|node()">
    <xsl:copy><xsl:apply-templates select="@*|node()" /></xsl:copy>
  </xsl:template>
  <xsl:template match="/*/@x:Class">
    <xsl:attribute name="x:Class">Alder.Avalonia.Gallery.Views.HomePreviews.<xsl:value-of select="substring-after(., 'Alder.Avalonia.Gallery.Views.')" /></xsl:attribute>
  </xsl:template>
  <xsl:template match="/*/*/g:ExampleCard">
    <xsl:if test="@x:Name=$card"><xsl:copy-of select="." /></xsl:if>
  </xsl:template>
</xsl:stylesheet>
