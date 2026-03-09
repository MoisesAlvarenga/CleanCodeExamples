$temas = @(
"01-nomes-significativos",
"02-funcoes",
"03-comentarios",
"04-formatacao",
"05-objetos-e-estruturas-de-dados",
"06-tratamento-de-erros",
"07-limites",
"08-testes-unitarios",
"09-classes",
"10-sistemas",
"11-concorrencia",
"12-refatoracao",
"13-code-smells"
)

foreach ($tema in $temas) {

    New-Item -ItemType Directory -Path $tema -Force | Out-Null

    $readmePath = "$tema/README.md"

$conteudo = @"
# $tema

## 📚 Conceito

Explique aqui o conceito baseado no livro Clean Code.

## ❌ Exemplo ruim

\`\`\`csharp
// código ruim aqui
\`\`\`

## ✅ Exemplo limpo

\`\`\`csharp
// código limpo aqui
\`\`\`

## 💡 Principais aprendizados

- Item 1
- Item 2
- Item 3
"@

    Set-Content -Path $readmePath -Value $conteudo
}