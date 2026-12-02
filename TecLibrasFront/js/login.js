const apiAuthUrl = "http://localhost:5079/api/auth";

document.addEventListener("DOMContentLoaded", () => {
  const btnEntrar = document.getElementById("btn-entrar-login");
  const userInput = document.getElementById("user");
  const passInput = document.getElementById("pass");

  const btnTogglePass = document.getElementById("btn-toggle-pass");
  const eyeIcon = document.getElementById("eye-icon");
  if (btnTogglePass && passInput && eyeIcon) {
    btnTogglePass.addEventListener("click", () => {
      const ehSenha = passInput.type === "password";
      passInput.type = ehSenha ? "text" : "password";
      eyeIcon.classList.toggle("fa-eye", !ehSenha);
      eyeIcon.classList.toggle("fa-eye-slash", ehSenha);
    });
  }

  // 🔐 FUNÇÃO PRINCIPAL DE LOGIN
  // Isolamos a lógica aqui para poder chamá-la de dois jeitos diferentes
  const realizarLogin = async () => {
    const email = userInput.value.trim();
    const senha = passInput.value;

    if (!email || !senha) {
      alert("Por favor, preencha o e-mail e a senha!");
      return;
    }

    try {
      const resposta = await fetch(`${apiAuthUrl}/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email: email, senha: senha })
      });

      // Lê o Result Wrapper retornado pela API ({ sucesso, mensagem, dados, erros })
      const resultado = await resposta.json();

      if (!resposta.ok || !resultado.sucesso) {
        alert(resultado.mensagem || "E-mail ou senha incorretos!");
        return;
      }

      // Dados reais do usuário vindos do banco MySQL
      const dadosUsuario = resultado.dados;

      // [ADICIONADO] Traduz o perfil do banco ('ADM', 'INTÉRPRETE', 'USUARIO')
      // para os nomes de controle que o seu script.js usa ('professor', 'interprete', 'aluno')
      let roleParaFront = "aluno";
      if (dadosUsuario.perfil === "ADM") {
        roleParaFront = "professor";
      } else if (dadosUsuario.perfil === "INTÉRPRETE") {
        roleParaFront = "interprete";
      }

      // [ALTERAÇÃO] Salva no localStorage os dados reais vindos do banco
      localStorage.setItem("teclibras_id", dadosUsuario.id);
      localStorage.setItem("teclibras_role", roleParaFront);
      localStorage.setItem("teclibras_user", dadosUsuario.nome);
      localStorage.setItem("teclibras_email", dadosUsuario.email);

      if (dadosUsuario.avatarUrl) {
        localStorage.setItem("teclibras_avatar", dadosUsuario.avatarUrl);
      } else {
        localStorage.removeItem("teclibras_avatar");
      }

      window.location.href = "index.html";
    } catch (erro) {
      console.error("Erro ao realizar login:", erro);
      alert("Erro ao conectar com o servidor. Verifique se a API está rodando.");
    }
    // if (usuario === "admin" && senha === "admin") {
    //   localStorage.setItem("teclibras_role", "professor");
    //   localStorage.setItem("teclibras_user", "Professor Admin");
    //   window.location.href = "index.html";
    // } else if (usuario === "aluno" && senha === "aluno") {
    //   localStorage.setItem("teclibras_role", "aluno");
    //   localStorage.setItem("teclibras_user", "Aluno");
    //   window.location.href = "index.html";
    // } else {
    //   alert("Usuário ou senha incorretos! Use 'admin' ou 'aluno'.");
    // }
  };

  // 🖱️ 1º JEITO: Ouvinte para o clique no botão "Entrar"
  if (btnEntrar) {
    btnEntrar.addEventListener("click", realizarLogin);
  }

  // ⌨️ 2º JEITO: Ouvinte para a tecla "Enter" dentro dos campos de texto
  const checarTeclaEnter = (evento) => {
    if (evento.key === "Enter") {
      realizarLogin();
    }
  };

  // Ativa a escuta do "Enter" tanto no campo de usuário quanto no de senha
  if (userInput) userInput.addEventListener("keydown", checarTeclaEnter);
  if (passInput) passInput.addEventListener("keydown", checarTeclaEnter);


  // ==========================================
  // [ADICIONADO] FLUXO DE TROCA DE SENHA (Link "Esqueceu a senha?")
  // ==========================================
  const linkEsqueceuSenha = Array.from(document.querySelectorAll("a"))
    .find(link => link.textContent.toLowerCase().includes("esqueceu"));

  if (linkEsqueceuSenha) {
    linkEsqueceuSenha.addEventListener("click", async (evento) => {
      evento.preventDefault();

      const email = prompt("Digite seu e-mail cadastrado:");
      if (!email || !email.trim()) return;

      try {
        // 1º Passo: Verifica no banco se o e-mail está cadastrado
        const respVerifica = await fetch(
          `${apiAuthUrl}/verificar-email?email=${encodeURIComponent(email.trim())}`
        );
        const resVerifica = await respVerifica.json();

        if (!respVerifica.ok || !resVerifica.sucesso) {
          alert("E-mail não cadastrado.");
          return; // Interrompe aqui se o e-mail não existir no banco
        }

      const novaSenha = prompt("Digite a nova senha (mínimo 6 caracteres):");
      if (!novaSenha) return;

      if (novaSenha.length < 6) {
        alert("A senha deve ter no mínimo 6 caracteres!");
        return;
      }

      const confirmarNovaSenha = prompt("Digite novamente a nova senha para confirmar:");
      if (!confirmarNovaSenha) return;

      if (novaSenha !== confirmarNovaSenha) {
        alert("As senhas não coincidem!");
        return;
      }

      const respRedefinir = await fetch(`${apiAuthUrl}/redefinir-senha`, {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({
            email: email.trim(),
            novaSenha: novaSenha,
            confirmarNovaSenha: confirmarNovaSenha
          })
        });

        const resRedefinir = await respRedefinir.json();
        alert(resRedefinir.mensagem || (resRedefinir.sucesso ? "Senha redefinida!" : "Erro ao redefinir senha."));
      } catch (erro) {
        console.error("Erro ao trocar senha:", erro);
        alert("Erro ao conectar com o servidor para trocar a senha.");
      }
    });
  }
  
  // ==========================================
  // INTEGRAÇÃO COM GOOGLE SIGN-IN
  // ==========================================

  async function handleGoogleLogin(response) {
      const token = response.credential;
      const payload = decodeJwtResponse(token);
      
      try {
      const resposta = await fetch(`${apiAuthUrl}/google`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          idGoogle: payload.sub,      // ID único da conta Google do usuário
          nome: payload.name,
          email: payload.email,
          avatarUrl: payload.picture || null
        })
      });

      const resultado = await resposta.json();

      if (!resposta.ok || !resultado.sucesso) {
        alert(resultado.mensagem || "Erro ao autenticar com o Google.");
        return;
      }

      const dadosUsuario = resultado.dados;

      // Traduz o perfil retornado do banco ('ADM', 'INTÉRPRETE', 'USUARIO')
      let roleParaFront = "aluno";
      if (dadosUsuario.perfil === "ADM") {
        roleParaFront = "professor";
      } else if (dadosUsuario.perfil === "INTÉRPRETE") {
        roleParaFront = "interprete";
      }

      localStorage.setItem("teclibras_id", dadosUsuario.id);
      localStorage.setItem("teclibras_role", roleParaFront);
      localStorage.setItem("teclibras_user", dadosUsuario.nome);
      localStorage.setItem("teclibras_email", dadosUsuario.email);

      if (dadosUsuario.avatarUrl) {
        localStorage.setItem("teclibras_avatar", dadosUsuario.avatarUrl);
      } else {
        localStorage.removeItem("teclibras_avatar");
      }

      window.location.href = "index.html";
    } catch (erro) {
      console.error("Erro no login com Google:", erro);
      alert("Erro ao conectar com o servidor para salvar o login do Google.");
    }
  }

  function decodeJwtResponse(token) {
      let base64Url = token.split('.')[1];
      let base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
      let jsonPayload = decodeURIComponent(window.atob(base64).split('').map(function(c) {
          return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
      }).join(''));
      return JSON.parse(jsonPayload);
  }

  // ⚠️ ESSA LINHA É O SEGREDO: 
  // Ela garante que o HTML consiga enxergar a função, mesmo que este arquivo 
  // seja carregado como módulo ou esteja protegido dentro de um escopo.
  window.handleGoogleLogin = handleGoogleLogin;

});